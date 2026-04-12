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
    public bool SAVE_LOGS { get; set; }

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
        SAVE_LOGS = true;
    }
}
