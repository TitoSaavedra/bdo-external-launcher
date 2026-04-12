using System;
using System.IO;
using System.Threading;
using System.Web.Script.Serialization;

public class ConfigLoader
{
    public LauncherConfig Load(string configPath)
    {
        LauncherConfig config = new LauncherConfig();

        if (!File.Exists(configPath))
        {
            return config;
        }

        try
        {
            string jsonString = File.ReadAllText(configPath);
            var serializer = new JavaScriptSerializer();
            return serializer.Deserialize<LauncherConfig>(jsonString) ?? new LauncherConfig();
        }
        catch
        {
            Console.WriteLine("Error leyendo config.json");
            Thread.Sleep(2000);
            return config;
        }
    }
}
