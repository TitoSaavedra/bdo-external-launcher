using System;
using System.IO;

public class AppLogger
{
    readonly object _sync = new object();
    readonly string _logDirectory;
    readonly bool _enabled;

    public AppLogger(bool enabled)
    {
        _enabled = enabled;
        string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        _logDirectory = Path.Combine(documents, "dev", "logs", "BdoExternalLauncher");

        if (_enabled)
        {
            Directory.CreateDirectory(_logDirectory);
        }
    }

    public string LogDirectory
    {
        get { return _logDirectory; }
    }

    public void Info(string message)
    {
        Write("INFO", message, null);
    }

    public void Warn(string message)
    {
        Write("WARN", message, null);
    }

    public void Error(string message, Exception ex)
    {
        Write("ERROR", message, ex);
    }

    void Write(string level, string message, Exception ex)
    {
        if (!_enabled)
        {
            return;
        }

        try
        {
            string filePath = Path.Combine(_logDirectory, string.Format("launcher-{0:yyyy-MM-dd}.log", DateTime.Now));
            string line = string.Format(
                "{0:yyyy-MM-dd HH:mm:ss.fff} [{1}] {2}",
                DateTime.Now,
                level,
                message);

            if (ex != null)
            {
                line = string.Format("{0} | {1}", line, ex);
            }

            lock (_sync)
            {
                File.AppendAllText(filePath, line + Environment.NewLine);
            }
        }
        catch
        {
            // Never block launcher execution because of logging failures.
        }
    }
}
