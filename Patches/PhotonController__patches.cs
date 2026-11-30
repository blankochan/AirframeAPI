using AirframeAPI.Registration;
using HarmonyLib;
using Il2Cpp;


namespace AirframeAPI.Patches;

[HarmonyPatch(typeof(PhotonController))]
internal static class PhotonController__patches
{

    [HarmonyPostfix]
    [HarmonyPatch(nameof(PhotonController.Connect))]
    public static void Connect_postfix(PhotonController __instance)
    {
        PhotonHandler.controller = __instance;
        PhotonHandler.networkingClient = __instance.client;

        __instance.client.LocalPlayer.CustomProperties.TryAdd("AirframeAPI", RegistrationAPI.BuildLocalPlayerRegistration().ToHashtable());
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(PhotonController.OnPhotonEventReceived))]
    public static void OnPhotonEventReceived__postfix(PhotonController __instance, Il2CppPhoton.Client.EventData __0) => PhotonHandler.OnEvent(__0);
}
