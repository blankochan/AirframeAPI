using Il2CppMenu;
namespace AirframeAPI.Features;

public static partial class Utilities
{
    public static string GameVersion = Page_MainPage.versionString.Split(' ').Last();
    public static string APIVersion = BuildInfo.Version;
}
