using System;
using System.IO;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Title = "Black Desert Online | Optimizer Launcher";
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;
        }
        catch (IOException)
        {
            // Sin consola real adjunta (por ejemplo, salida redirigida). No es fatal.
        }

        var ui = new LauncherConsoleUi();
        ui.ConfigureWindow();
        var configLoader = new ConfigLoader();

        string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        LauncherConfig config = configLoader.Load(configPath);

        var logger = new AppLogger(config.SAVE_LOGS);
        var autoLoginService = new AutoLoginService(logger);
        var launcher = new GameLauncher(ui, autoLoginService, logger);

        logger.Info("Launcher iniciado.");
        logger.Info(string.Format("SAVE_LOGS={0}", config.SAVE_LOGS));
        logger.Info(string.Format("Logs en: {0}", logger.LogDirectory));

        ui.DrawHeader();

        int waitTime = ParseWaitTime(config.TIMEOUT);
        ui.DrawStatusPanel(config, waitTime);

        bool isSteam = ui.SelectVersion(config.DEFAULT, waitTime);
        launcher.CopyPasswordIfNeeded(config, isSteam);

        try
        {
            launcher.Start(config, isSteam, args);
            ui.ShowSuccess("Juego iniciado.");
            logger.Info("Flujo completado correctamente.");
            Thread.Sleep(1200);
        }
        catch (Exception ex)
        {
            ui.ShowError(string.Format("Error critico: {0}", ex.Message));
            logger.Error("Fallo en flujo principal del launcher.", ex);
            Thread.Sleep(2500);
        }
    }

    static int ParseWaitTime(string timeoutValue)
    {
        int waitTime = 5;
        int.TryParse(timeoutValue, out waitTime);

        if (waitTime < 1)
        {
            waitTime = 1;
        }

        return waitTime;
    }
}
