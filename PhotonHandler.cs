using AirframeAPI.Registration;
using AirframeAPI.Interfaces;
using AirframeAPI.Extensions;
using Il2CppPhoton.Realtime;
using Il2CppPhoton.Client;
using Il2Cpp;

namespace AirframeAPI;

internal static class PhotonHandler
{
    public static MelonLoader.MelonLogger.Instance Logger => AirframeAPI_Core.Logger;
#pragma warning disable CS8618
    public static RealtimeClient networkingClient;
    public static PhotonController controller;

    public static int? LastRoomCode;
    public static RoomRegistrationInfo? LastRoomInfo;

    public static Dictionary<IDisableable, bool> originalDisablableStates = new(capacity: RegistrationAPI.DisableableMods.Count);

#if DEBUG
    public static object UETest;
#endif

#pragma warning restore CS8618

    public static void OnEvent(EventData eventData)
    {
        if (eventData.Code == (byte)PhotonController.CustomEventCode.SwapQuantumRooms)
            UpdateLastRoomRegistrationInfo(networkingClient.CurrentRoom);

        if (eventData.Code == EventCode.GameList)
            ParseRooms(eventData[ParameterCode.GameList].Cast<PhotonHashtable>());
        if (eventData.Code == EventCode.GameListUpdate)
        {
            ParseRooms(eventData[ParameterCode.GameList].Cast<PhotonHashtable>());
        }
    }

    public static void HandleLastRoomInfo()
    {

        if (LastRoomCode == null || LastRoomInfo == null)
            if (networkingClient.CurrentRoom.CustomProperties.ContainsKey("AirframeAPI"))
            {
                UpdateLastRoomRegistrationInfo(networkingClient.CurrentRoom);
            }

        if (LastRoomCode != null || LastRoomInfo != null)
        {
            AddAirframeAPI_ToRoom(networkingClient.CurrentRoom);
        }
    }

    public static void ClearLastRoomRegistrationInfo()
    {
        LastRoomCode = null;
        LastRoomInfo = null;
    }

    public static void UpdateLastRoomRegistrationInfo(Room room)
    {
        if (room.CustomProperties.TryGetValue("AirframeAPI", out var apiTableValue))
        {

            PhotonHashtable? apiTable = apiTableValue.TryCast<PhotonHashtable>();
            if (apiTable != null)
            {
                if (RoomRegistrationInfo.TryParseFromHashtable(apiTable, out var roomRegistrationInfo))
                {

                    LastRoomInfo = roomRegistrationInfo;
                    LastRoomCode = room.CustomProperties.GetIntOrZero("ROOM_CODE_INT");
                }
            }
        }
    }

    public static void RestoreOriginalDisabledState()
    {
        throw new NotImplementedException("see message in PhotonHandler.HandleDisableableMods");

        foreach (var kvp in originalDisablableStates)
        {
            (IDisableable disableable, bool enabled) = kvp;
            if (enabled && !disableable.Enabled)
                disableable.Enable();

            if (!enabled && disableable.Enabled)
                disableable.Disable();

        }
    }

    public static void OnMainMenuLoaded()
    {
        ClearLastRoomRegistrationInfo();
        //RestoreOriginalDisabledState();
        AirframeAPI.Features.Utilities.Events.InvokeMainMenuLoaded();
    }

    public static void AddAirframeAPI_ToRoom(Room room)
    {
        if (room.CustomProperties.ContainsKey("AirframeAPI"))
            return; // already has AirframeAPI 
        if (networkingClient.LocalPlayer.IsMasterClient) // only the host should manage AirframeAPI
            if (room.CustomProperties.GetIntOrZero("ROOM_CODE_INT") == LastRoomCode)
            {

                if (LastRoomInfo != null)
                {

                    Logger.Msg($"Installing AirframeAPI to {room.Name}");
                    PhotonHashtable propsToSet = new(1)
                    {
                        ["AirframeAPI"] = LastRoomInfo.ToHashtable(),
                        ["IS_PRIVATE_GAME"] = LastRoomInfo.RequiredMods.Count() > 0,
                    };

                    room.SetPropertiesListedInLobby(room.PropertiesListedInLobby.Append("AirframeAPI").ToIl2CppReferenceArray());
                    room.SetCustomProperties(propsToSet);
                }
            }
            else ClearLastRoomRegistrationInfo();
    }

    private static void saveOriginalDisablableStates()
    {
        foreach (var mod in RegistrationAPI.DisableableMods)
        {
            if (mod.Melon is IDisableable disableableMelon)
                originalDisablableStates.Add(disableableMelon, disableableMelon.Enabled);
        }
    }

    public static void HandleDisableableMods(PhotonHashtable roomProps)
    {
        throw new NotImplementedException("Partially implemented");
        /// there is a logic issue here
        /// its not going to disable mods in vannilla rooms
        /// In the meantime, CanBeDisabled, will not be implictily VannillaCompatible
        /// because i need to get 1.0.0 out as soon as possible

        if (LastRoomCode != null || LastRoomInfo != null) return;
        saveOriginalDisablableStates();

        if (roomProps.TryGetValue("AirframeAPI", out var apiTableValue))
        {
            if (apiTableValue is PhotonHashtable apiTable)
                if (RoomRegistrationInfo.TryParseFromHashtable(apiTable, out var roomInfo))
                {
                    IEnumerable<RegistrationInfo> remoteModsThatCanBeDisabled = roomInfo.RequiredMods
                      .Where(info => info.Tags.HasTag(ModTags.CanBeDisabled));

                    for (int i = 0; i < RegistrationAPI.DisableableMods.Count; i++)
                    {
                        RegistrationInfo localMod = RegistrationAPI.DisableableMods[i];
                        RegistrationInfo? remoteMod = remoteModsThatCanBeDisabled.FirstOrDefault(
                            info => info.Name == localMod.Name);
                        IDisableable localModIDisablable = localMod.Melon as IDisableable ?? null!; // last bit is just to suppress the warning


                        if (remoteMod != null)
                        {
                            if (!localModIDisablable.Enabled)
                                if (!localModIDisablable.Enable())
                                {
                                    controller.LeaveRoom(); // leave cuz it errored
                                    Logger.BigError($"Leaving room because could not enable disabled mod '{localMod.Name}'");
                                }
                        }
                        else // disable mods that are not mutually installed
                        {
                            if (localModIDisablable.Enabled)
                                if (!localModIDisablable.Disable())
                                {
                                    controller.LeaveRoom(); // leave cuz it errored
                                    Logger.BigError($"Leaving room because could not disable'{localMod.Name}'");
                                }
                        }

                    }
                }
        }
        else // Disable all disablable mods if vannila game
        {

        }
    }

    public static void ParseRooms(PhotonHashtable rooms)
    // TODO: parsing rooms is super slow, need to optimize ASAP 
    {

        AirframeAPI_Core.Logger.Msg("asked to parse");
        bool findRoomByPredicate(Predicate<PhotonControllerRoomData> predicate, out PhotonControllerRoomData roomData, out int roomIndex)
        {
            for (int i = 0; i < controller.availableRooms.Count; i++)
            {
                roomData = controller.availableRooms[i];
                if (predicate.Invoke(roomData))
                {
                    roomIndex = i;
                    return true;
                }
            }
            roomData = null!;
            roomIndex = -1;
            return false;
        }

        void HideRoom(PhotonControllerRoomData roomData, int roomIndex, string Reason = "Unspecified")
        {
            Logger.Msg($"HideRoom {roomData}");
            roomData.isPrivate = true;
            controller.availableRooms[roomIndex] = roomData;
        }

        void ShowRoom(PhotonControllerRoomData roomData, int roomIndex, string Reason = "Unspecified")
        {
            Logger.Msg($"ShowRoom {roomData}");
            roomData.isPrivate = false;
            controller.availableRooms[roomIndex] = roomData;
        }


#if DEBUG
        if (UETest == null)
#endif
            UETest = (controller.availableRooms, rooms);
        foreach (var kvp in rooms)
        {
            string roomName = kvp.Key.ToString();
            PhotonHashtable lobbyProps = kvp.Value.Cast<PhotonHashtable>();

            if (findRoomByPredicate(room => room.name == roomName, out var roomData, out var roomIndex))
            {
                AirframeAPI_Core.Logger.Msg("found roomData");
                if (RegistrationAPI.RegisteredMods.Any(modInfo => !modInfo.Tags.HasTag(ModTags.CanJoinVanilla)))
                {
                    // if we arent vanilla compatible, hide all vanilla rooms
                    if (!lobbyProps.ContainsKey("AirframeAPI"))
                    {
                        HideRoom(roomData, roomIndex);
                        continue;
                    }
                }

                if (lobbyProps.TryGetValue("AirframeAPI", out var apiTableValue))
                {
                    PhotonHashtable? apiTable = apiTableValue.TryCast<PhotonHashtable>();
                    if (apiTable != null)
                    {
                        if (RoomRegistrationInfo.TryParseFromHashtable(apiTable, out var roomRegistrationInfo))
                        {

                            bool shouldSee = true;
                            if (roomRegistrationInfo.IsActuallyPrivate)
                                shouldSee = false;

                            foreach (RegistrationInfo remoteMod in roomRegistrationInfo.RequiredMods)
                            {
                                RegistrationInfo? localMod = RegistrationAPI.RegisteredMods.FirstOrDefault(
                                  localMod => localMod!.Name == remoteMod.Name,
                                  defaultValue: null);

                                if (localMod != null)
                                {
                                    if (!localMod.CheckCompatibility(remoteMod))
                                    {
                                        // hide if mod incompatible
                                        shouldSee = false;
                                        HideRoom(roomData, roomIndex, "Incompatible mod versions");
                                    }
                                }
                                else // hide if we dont have the mod installed
                                {
                                    shouldSee = false;
                                    HideRoom(roomData, roomIndex, "Mod not installed");
                                }
                            }

                            if (shouldSee)
                                ShowRoom(roomData, roomIndex);
                            else
                                HideRoom(roomData, roomIndex);

                        }
                    }
                }

            }
        }
    }
}
