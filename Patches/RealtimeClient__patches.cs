using AirframeAPI.Registration;
using AirframeAPI.Extensions;
using Il2CppPhoton.Realtime;
using AirframeAPI.Features;
using Il2CppPhoton.Client;
using HarmonyLib;
using Il2Cpp;

namespace AirframeAPI.Patches;


[HarmonyPatch(typeof(RealtimeClient))]
public static class RealtimeClient__patches
{

    [HarmonyPrefix]
    [HarmonyPatch(nameof(RealtimeClient.OpCreateRoom))]
    public static void OpCreateRoom__prefix(RealtimeClient __instance, EnterRoomArgs enterRoomArgs)
    {

        bool isPrivateRoom = enterRoomArgs.RoomOptions.CustomRoomProperties.GetBoolOrFalse("IS_PRIVATE_GAME");
        RoomRegistrationInfo roomRegistrationInfo = RegistrationAPI.BuildRoomRegistration(isPrivateRoom);

        if (roomRegistrationInfo.RequiredMods.Count() > 0)
        {
            enterRoomArgs.RoomOptions.CustomRoomPropertiesForLobby = enterRoomArgs.RoomOptions.CustomRoomPropertiesForLobby.AddItem("AirframeAPI").ToIl2CppReferenceArray();
            enterRoomArgs.RoomOptions.CustomRoomProperties.TryAdd("AirframeAPI", roomRegistrationInfo.ToHashtable());
            if (!isPrivateRoom)
                enterRoomArgs.RoomOptions.CustomRoomProperties["IS_PRIVATE_GAME"] = roomRegistrationInfo.RequiredMods.Count() > 0;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(RealtimeClient.GameEnteredOnGameServer))]
    public static void GameEnteredOnGameServer__postfix(RealtimeClient __instance, OperationResponse operationResponse)
    {
        __instance.Service();
        //PhotonHandler.HandleDisableableMods(__instance.CurrentRoom.CustomProperties);

        PhotonHandler.HandleLastRoomInfo();
        Utilities.Events.InvokeOnEnteredRoom(__instance.CurrentRoom);

    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(RealtimeClient.OpJoinLobby))]
    public static void OpJoinLobby__prefix(RealtimeClient __instance, ref TypedLobby lobby)
    {
        if (RegistrationAPI.FailsafeActive)
            if (lobby == null)
            {
                lobby = new("AirframeAPI Fail-safe lobby (github.com/blankochan/AirframeAPI)", LobbyType.Default);
                AirframeAPI_Core.Logger.BigError("Failsafe active, this client will be seperated from the vannilla game pool, and you will likely experience instablity");
            }
    }
}
