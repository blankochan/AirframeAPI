using AirframeAPI.Registration;
using MelonLoader.Utils;
using MelonLoader;

[assembly: MelonPriority(-1000)] // load super early incase somebody needs to use one of our statics
[assembly: MelonInfo(typeof(AirframeAPI.AirframeAPI_Core), AirframeAPI.BuildInfo.Name, AirframeAPI.BuildInfo.Version, AirframeAPI.BuildInfo.Author, AirframeAPI.BuildInfo.DownloadUrl)]
[assembly: MelonGame("Videocult", "Airframe")]
[assembly: MelonColor(255, 176, 11, 19)] // #B00B13 heheheheheheh (blood red)
[assembly: MelonAuthorColor(255, 255, 170, 238)] // #FAE (pink)

[assembly: AirframeModTags(typeof(AirframeAPI.AirframeAPI_Core), ModTags.IsLocalClientOnly)]


namespace AirframeAPI;

internal class AirframeAPI_Core : MelonMod
{

#pragma warning disable CS8618
    internal static AirframeAPI_Core Instance;
    internal static MelonLogger.Instance Logger => Instance.LoggerInstance;
#pragma warning restore CS8618

    private string _configPath = Path.Combine(MelonEnvironment.UserDataDirectory, "AirframeAPI.toml");
    private static MelonPreferences_Category _apiPrefs = MelonPreferences.CreateCategory("AirframeAPI");

    public override void OnEarlyInitializeMelon()
    {
        Instance = this;
        _apiPrefs.SetFilePath(_configPath, autoload: true, printmsg: false);
        if (File.Exists(_configPath))
            _apiPrefs.LoadFromFile(printmsg: false);
        else
            _apiPrefs.SaveToFile(printmsg: true);
    }

    public override void OnLateInitializeMelon()
    {
        RegistrationAPI.RegisterAttributeBasedMelons();
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (sceneName is "MainMenu")
            PhotonHandler.OnMainMenuLoaded();
    }
}
