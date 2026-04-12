using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

public class AffinityService
{
    readonly AppLogger _logger;

    public AffinityService(AppLogger logger)
    {
        _logger = logger;
    }

    public void EnsureApplied(Process initialProcess, string expectedPath, string launchedExe, string affinityHex, int timeoutMs)
    {
        if (string.IsNullOrEmpty(affinityHex))
        {
            throw new Exception("AFFINITY vacia en config.json");
        }

        long mask;
        try
        {
            mask = Convert.ToInt64(affinityHex, 16);
        }
        catch
        {
            throw new Exception("AFFINITY invalida. Debe ser hexadecimal, por ejemplo 5554.");
        }

        if (mask <= 0)
        {
            throw new Exception("AFFINITY invalida. La mascara debe ser mayor que 0.");
        }

        DateTime deadline = DateTime.Now.AddMilliseconds(timeoutMs);
        string launchedName = Path.GetFileNameWithoutExtension(launchedExe);
        string lastError = "No se encontro un proceso valido para aplicar affinity.";

        while (DateTime.Now < deadline)
        {
            List<Process> candidates = CollectCandidateProcesses(initialProcess, expectedPath, launchedName);

            int i;
            for (i = 0; i < candidates.Count; i++)
            {
                string error;
                if (TrySetAffinity(candidates[i], mask, out error))
                {
                    _logger.Info(string.Format("Affinity aplicada. Mascara={0} PID={1}", affinityHex, candidates[i].Id));
                    return;
                }

                if (!string.IsNullOrEmpty(error))
                {
                    lastError = error;
                }
            }

            Thread.Sleep(250);
        }

        _logger.Warn(string.Format("No se pudo aplicar affinity {0}. Ultimo detalle: {1}", affinityHex, lastError));
        throw new Exception(string.Format("No se pudo aplicar affinity {0}. Detalle: {1}", affinityHex, lastError));
    }

    List<Process> CollectCandidateProcesses(Process initialProcess, string expectedPath, string launchedName)
    {
        List<Process> list = new List<Process>();

        if (initialProcess != null)
        {
            AddCandidate(list, initialProcess);
        }

        Process[] byName = Process.GetProcessesByName(launchedName);
        int i;
        for (i = 0; i < byName.Length; i++)
        {
            AddCandidate(list, byName[i]);
        }

        Process[] all = Process.GetProcesses();
        for (i = 0; i < all.Length; i++)
        {
            Process p = all[i];
            string processPath;

            if (TryGetProcessPath(p, out processPath) && IsSameDirectory(processPath, expectedPath))
            {
                AddCandidate(list, p);
            }
        }

        return list;
    }

    bool TrySetAffinity(Process process, long mask, out string error)
    {
        error = null;

        if (process == null)
        {
            error = "Proceso nulo.";
            return false;
        }

        try
        {
            process.Refresh();

            if (process.HasExited)
            {
                error = "El proceso objetivo ya termino.";
                return false;
            }

            long allowedMask = (long)process.ProcessorAffinity;
            long finalMask = mask & allowedMask;

            if (finalMask <= 0)
            {
                error = string.Format("Mascara fuera de CPUs permitidas. Requested={0:X}, Allowed={1:X}", mask, allowedMask);
                return false;
            }

            process.ProcessorAffinity = (IntPtr)finalMask;
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    void AddCandidate(List<Process> list, Process process)
    {
        if (process == null)
        {
            return;
        }

        int i;
        for (i = 0; i < list.Count; i++)
        {
            if (list[i].Id == process.Id)
            {
                return;
            }
        }

        list.Add(process);
    }

    bool TryGetProcessPath(Process process, out string processPath)
    {
        processPath = null;

        try
        {
            if (process == null || process.HasExited)
            {
                return false;
            }

            processPath = process.MainModule.FileName;
            return !string.IsNullOrEmpty(processPath);
        }
        catch
        {
            return false;
        }
    }

    bool IsSameDirectory(string filePath, string expectedPath)
    {
        if (string.IsNullOrEmpty(filePath) || string.IsNullOrEmpty(expectedPath))
        {
            return false;
        }

        string dir = Path.GetDirectoryName(filePath);
        if (string.IsNullOrEmpty(dir))
        {
            return false;
        }

        return string.Equals(
            Path.GetFullPath(dir).TrimEnd('\\'),
            Path.GetFullPath(expectedPath).TrimEnd('\\'),
            StringComparison.OrdinalIgnoreCase);
    }
}
