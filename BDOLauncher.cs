using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Web.Script.Serialization;


public class LauncherConfig
{
    public string DEFAULT { get; set; }
    public string TIMEOUT { get; set; }
    public string AFFINITY { get; set; }
    public string NONSTEAM_LOCATION { get; set; }
    public string NONSTEAM_LAUNCH { get; set; }
    public string STEAM_LOCATION { get; set; }
    public string STEAM_LAUNCH { get; set; }
    public string NON_STEAM_PASSWORD { get; set; }

    public LauncherConfig()
    {
        DEFAULT = "1";
        TIMEOUT = "5";
        AFFINITY = "5554";
        NONSTEAM_LOCATION = "";
        NONSTEAM_LAUNCH = "";
        STEAM_LOCATION = "";
        STEAM_LAUNCH = "";
        NON_STEAM_PASSWORD = "";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Black Desert Online | Optimizer Launcher";
        Console.CursorVisible = false;

        string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        LauncherConfig config = new LauncherConfig();

        if (File.Exists(configPath))
        {
            try
            {
                string jsonString = File.ReadAllText(configPath);
                var serializer = new JavaScriptSerializer();
                config = serializer.Deserialize<LauncherConfig>(jsonString) ?? new LauncherConfig();
            }
            catch
            {
                Console.WriteLine("Error leyendo config.json");
                Thread.Sleep(2000);
            }
        }

        DrawHeader();

        string statusPass = string.IsNullOrEmpty(config.NON_STEAM_PASSWORD) ? "OFF" : "READY";
        string defaultLabel = config.DEFAULT == "2" ? "STEAM" : "NON-STEAM";

        int waitTime = 5;
        int.TryParse(config.TIMEOUT, out waitTime);
        if (waitTime < 1) waitTime = 1;

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(" ┌──────────────────────────────────────────────────────────────┐");
        Console.WriteLine(string.Format(" │ AFFINITY: {0,-10} | TIMEOUT: {1,-3}s | PASS: {2,-5}        │", config.AFFINITY, waitTime, statusPass));
        Console.WriteLine(string.Format(" │ DEFAULT : {0,-10}                                            │", defaultLabel));
        Console.WriteLine(" └──────────────────────────────────────────────────────────────┘");

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  Selecciona version:");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("     [1] Non-Steam (Launcher original)");
        Console.WriteLine("     [2] Steam (Overlay activo)");

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(string.Format("     Default actual: [{0}]", config.DEFAULT));

        DateTime endTime = DateTime.Now.AddSeconds(waitTime);

        while (DateTime.Now < endTime && !Console.KeyAvailable)
        {
            int remaining = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(string.Format("\r     Auto inicio en {0}s... presiona [1] o [2] ", remaining).PadRight(72));

            Thread.Sleep(200);
        }

        Console.WriteLine();

        string choice = Console.KeyAvailable ? Console.ReadKey(true).KeyChar.ToString() : config.DEFAULT;
        bool isSteam = (choice == "2");

        if (!isSteam && !string.IsNullOrEmpty(config.NON_STEAM_PASSWORD))
        {
            CopyToClipboard(config.NON_STEAM_PASSWORD);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n     [INFO] Contrasena copiada al portapapeles.");
        }

        string path = isSteam ? config.STEAM_LOCATION : config.NONSTEAM_LOCATION;
        string exe = isSteam ? config.STEAM_LAUNCH : config.NONSTEAM_LAUNCH;

        if (string.IsNullOrEmpty(exe) || !Directory.Exists(path))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n     [ERR] Ruta invalida. Revisa config.json");
            Console.ReadLine();
            return;
        }

        try
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n     [INFO] Iniciando Black Desert...");

            ProcessStartInfo si = new ProcessStartInfo();
            si.FileName = Path.Combine(path, exe);
            si.WorkingDirectory = path;
            si.UseShellExecute = true;

            if (isSteam) si.Arguments = string.Join(" ", args);

            Process bdo = Process.Start(si);
            bdo.ProcessorAffinity = (IntPtr)Convert.ToInt32(config.AFFINITY, 16);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("     [OK] Juego iniciado correctamente.");

            bdo.WaitForExit();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(string.Format("\n     [ERR] Error critico: {0}", ex.Message));
            Console.ReadLine();
        }
    }

    static void DrawHeader()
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

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("                       BLACK DESERT ONLINE | OPTIMIZER LAUNCHER");
        Console.WriteLine();
    }


    static void CopyToClipboard(string text)
    {
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo("clip.exe");
            psi.UseShellExecute = false;
            psi.RedirectStandardInput = true;
            psi.CreateNoWindow = true;

            using (Process p = Process.Start(psi))
            {
                p.StandardInput.Write(text);
                p.StandardInput.Close();
                p.WaitForExit();
            }
        }
        catch { }
    }
}
