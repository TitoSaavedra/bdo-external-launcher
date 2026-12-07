using System;
using System.Diagnostics;
using System.IO;

public class GameLauncher
{
    readonly LauncherConsoleUi _ui;
    readonly AutoLoginService _autoLoginService;
    readonly AppLogger _logger;

    public GameLauncher(LauncherConsoleUi ui, AutoLoginService autoLoginService, AppLogger logger)
    {
        _ui = ui;
        _autoLoginService = autoLoginService;
        _logger = logger;
    }

    public void CopyPasswordIfNeeded(LauncherConfig config, bool isSteam)
    {
        if (isSteam || string.IsNullOrEmpty(config.NON_STEAM_PASSWORD))
        {
            return;
        }

        try
        {
            ProcessStartInfo psi = new ProcessStartInfo("clip.exe");
            psi.UseShellExecute = false;
            psi.RedirectStandardInput = true;
            psi.CreateNoWindow = true;

            using (Process p = Process.Start(psi))
            {
                p.StandardInput.Write(config.NON_STEAM_PASSWORD);
                p.StandardInput.Close();
                p.WaitForExit();
            }

            _logger.Info("Password copiada al portapapeles para modo Non-Steam.");
        }
        catch (Exception ex)
        {
            _logger.Warn(string.Format("No se pudo copiar password al portapapeles: {0}", ex.Message));
        }
    }

    public void Start(LauncherConfig config, bool isSteam, string[] args)
    {
        string path = isSteam ? config.STEAM_LOCATION : config.NONSTEAM_LOCATION;
        string exe = isSteam ? config.STEAM_LAUNCH : config.NONSTEAM_LAUNCH;

        if (string.IsNullOrEmpty(exe) || !Directory.Exists(path))
        {
            throw new Exception("Ruta invalida. Revisa config.json");
        }

        _ui.ShowInfo("Iniciando Black Desert...");
        _logger.Info(string.Format("Intentando iniciar juego. Mode={0}, Path={1}, Exe={2}", isSteam ? "Steam" : "NonSteam", path, exe));

        ProcessStartInfo si = new ProcessStartInfo();
        si.FileName = Path.Combine(path, exe);
        si.WorkingDirectory = path;
        si.UseShellExecute = true;

        if (isSteam)
        {
            si.Arguments = string.Join(" ", args);
        }

        Process startedProcess = Process.Start(si);
        _logger.Info(string.Format("Proceso inicial lanzado. PID={0}", startedProcess != null ? startedProcess.Id : -1));

        if (!isSteam && config.AUTO_PASTE_PASSWORD && !string.IsNullOrEmpty(config.NON_STEAM_PASSWORD))
        {
            bool pasted = _ui.RunWithSpinner(
                "Buscando ventana de PAPatcher...",
                () => _autoLoginService.TryPastePassword(config.PA_WINDOW_HINT, 20000));

            if (pasted)
            {
                _ui.ShowInfo("Password pegada automaticamente en PAPatcher.");
            }
            else
            {
                _ui.ShowInfo("No se detecto la ventana de PAPatcher. Ya esta copiada, pegala manualmente (Ctrl+V).");
            }
        }
    }
}
