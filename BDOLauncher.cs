using System;
using System.Collections.Generic;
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
        string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        LauncherConfig config = new LauncherConfig();

        if (File.Exists(configPath))
        {
            try
            {
                string jsonString = File.ReadAllText(configPath);
                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                config = serializer.Deserialize<LauncherConfig>(jsonString);
            }
            catch
            {
                Console.WriteLine(" [!] Error al leer config.json. Usando valores por defecto.");
                Thread.Sleep(2000);
            }
        }

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(@" ____  _        _    ____ _  __   ____  _____ ____  _____ ____ _____ ");
        Console.WriteLine(@"| __ )| |      / \  / ___| |/ /  |  _ \| ____/ ___|| ____|  _ \_   _|");
        Console.WriteLine(@"|  _ \| |     / _ \| |   | ' /   | | | |  _| \___ \|  _| | |_) || |  ");
        Console.WriteLine(@"| |_) | |___ / ___ \ |___| . \   | |_| | |___ ___) | |___|  _ < | |  ");
        Console.WriteLine(@"|____/|_____/_/   \_\____|_|\_\  |____/|_____|____/|_____|_| \_\|_|  ");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(" ____________________________________________________________________");
        Console.ForegroundColor = ConsoleColor.Gray;
        string statusPass = string.IsNullOrEmpty(config.NON_STEAM_PASSWORD) ? "OFF" : "READY";
        Console.WriteLine(string.Format("  AFFINITY: {0}  |  PASS-COPY: {1}", config.AFFINITY, statusPass));
        Console.WriteLine(" ____________________________________________________________________\n");

        Console.ResetColor();
        Console.WriteLine("  Selecciona tu versión:");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("  [1] Launcher Original (Non-Steam)");
        Console.WriteLine("  [2] Steam Version (Overlay Active)");
        Console.WriteLine();

        int waitTime = 5;
        int.TryParse(config.TIMEOUT, out waitTime);
        DateTime endTime = DateTime.Now.AddSeconds(waitTime);

        while (DateTime.Now < endTime && !Console.KeyAvailable)
        {
            int remaining = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(string.Format("\r  >> Iniciando en: {0}s... ", remaining));
            Thread.Sleep(200);
        }

        string choice = Console.KeyAvailable ? Console.ReadKey(true).KeyChar.ToString() : config.DEFAULT;
        bool isSteam = (choice == "2");

        if (!isSteam && !string.IsNullOrEmpty(config.NON_STEAM_PASSWORD))
        {
            CopyToClipboard(config.NON_STEAM_PASSWORD);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n\n  [!] Contraseña copiada al portapapeles.");
        }

        string path = isSteam ? config.STEAM_LOCATION : config.NONSTEAM_LOCATION;
        string exe = isSteam ? config.STEAM_LAUNCH : config.NONSTEAM_LAUNCH;

        if (string.IsNullOrEmpty(exe) || !Directory.Exists(path))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\n [!] Error: No se encontró la ruta. Revisa config.json");
            Console.ReadLine(); return;
        }

        try
        {
            ProcessStartInfo si = new ProcessStartInfo();
            si.FileName = Path.Combine(path, exe);
            si.WorkingDirectory = path;
            si.UseShellExecute = true;

            if (isSteam) si.Arguments = string.Join(" ", args);

            Process bdo = Process.Start(si);
            bdo.ProcessorAffinity = (IntPtr)Convert.ToInt32(config.AFFINITY, 16);

            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" [OK] Black Desert iniciado.");

            bdo.WaitForExit();
        }
        catch (Exception ex)
        {
            Console.WriteLine(string.Format("\n [!] Error crítico: {0}", ex.Message));
            Console.ReadLine();
        }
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