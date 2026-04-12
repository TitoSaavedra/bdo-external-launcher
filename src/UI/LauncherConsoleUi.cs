using System;
using System.Threading;

public class LauncherConsoleUi
{
    public void DrawHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine();
        Console.WriteLine("   ██████╗ ██╗      █████╗  ██████╗██╗  ██╗    ██████╗ ███████╗███████╗███████╗██████╗ ████████╗");
        Console.WriteLine("   ██╔══██╗██║     ██╔══██╗██╔════╝██║ ██╔╝    ██╔══██╗██╔════╝██╔════╝██╔════╝██╔══██╗╚══██╔══╝");
        Console.WriteLine("   ██████╔╝██║     ███████║██║     █████╔╝     ██║  ██║█████╗  ███████╗█████╗  ██████╔╝   ██║   ");
        Console.WriteLine("   ██╔══██╗██║     ██╔══██║██║     ██╔═██╗     ██║  ██║██╔══╝  ╚════██║██╔══╝  ██╔══██╗   ██║   ");
        Console.WriteLine("   ██████╔╝███████╗██║  ██║╚██████╗██║  ██╗    ██████╔╝███████╗███████║███████╗██║  ██║   ██║   ");
        Console.WriteLine("   ╚═════╝ ╚══════╝╚═╝  ╚═╝ ╚═════╝╚═╝  ╚═╝    ╚═════╝ ╚══════╝╚══════╝╚══════╝╚═╝  ╚═╝   ╚═╝   ");
        Console.WriteLine("                       BLACK DESERT ONLINE | OPTIMIZER LAUNCHER");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("   ------------------------------------------------------------");
        Console.WriteLine();
    }

    public void DrawStatusPanel(LauncherConfig config, int waitTime)
    {
        string statusPass = string.IsNullOrEmpty(config.NON_STEAM_PASSWORD) ? "OFF" : "READY";
        string defaultLabel = config.DEFAULT == "2" ? "STEAM" : "NON-STEAM";

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(" +------------------------------------------------------------+");
        Console.WriteLine(string.Format(" | AFFINITY: {0,-10} | TIMEOUT: {1,-3}s | PASS: {2,-5}      |", config.AFFINITY, waitTime, statusPass));
        Console.WriteLine(string.Format(" | DEFAULT : {0,-10}                                          |", defaultLabel));
        Console.WriteLine(" +------------------------------------------------------------+");
        Console.WriteLine();
    }

    public bool SelectVersion(string defaultChoice, int waitTime)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  Selecciona version:");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("     [1] Non-Steam (Launcher original)");
        Console.WriteLine("     [2] Steam (Overlay activo)");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(string.Format("     Default actual: {0}", defaultChoice));
        Console.WriteLine();

        DateTime endTime = DateTime.Now.AddSeconds(waitTime);

        while (DateTime.Now < endTime && !Console.KeyAvailable)
        {
            int remaining = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(string.Format("\r     Auto inicio en {0}s... presiona [1] o [2] ", remaining).PadRight(72));
            Thread.Sleep(200);
        }

        Console.WriteLine();
        string choice = Console.KeyAvailable ? Console.ReadKey(true).KeyChar.ToString() : defaultChoice;
        return choice == "2";
    }

    public void ShowInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(string.Format("\n     [INFO] {0}", message));
    }

    public void ShowSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(string.Format("     [OK] {0}", message));
    }

    public void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(string.Format("\n     [ERR] {0}", message));
    }
}
