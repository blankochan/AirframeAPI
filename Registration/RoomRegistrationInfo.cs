using AirframeAPI.Extensions;
using Il2CppPhoton.Client;
using Il2Cpp;

namespace AirframeAPI.Registration;

public record RoomRegistrationInfo
{
    public const int SpecVersion = 1;


    public bool IsActuallyPrivate;
    public IEnumerable<RegistrationInfo> RequiredMods;

    public List<RegistrationInfo> GetMutualMods()
    {
        List<RegistrationInfo> mutualMods = new();
        foreach (RegistrationInfo remoteMod in RequiredMods)
        {
            RegistrationInfo? localMod = RegistrationAPI.RegisteredMods.FirstOrDefault(info => info!.Name == remoteMod.Name, defaultValue: null);
            if (localMod != null)
                mutualMods.Add(localMod);
        }
        return mutualMods;
    }

    public PhotonHashtable ToHashtable()
    /// The schema for room properties should be as follows
    /// Room.CustomProperties Root (HashTable) ->
    ///   AirframeAPI (RoomRegistrationInfo as HashTable) ->
    ///     SpecVersion (int) = 1
    ///     IsActuallyPrivate (bool) // This exists because we spoof as a private room to hide from vanillas
    ///     RequiredMods (ReferenceArray<HashTable>) -> 
    ///       // should only include mods that are tagged with ModTags.RequiredToConnect for network effiency
    ///       ModA (RegistrationInfo As a HashTable)
    ///       ModB (RegistrationInfo As a HashTable)
    ///       ModC (RegistrationInfo As a HashTable)
    {
        const int capacity = 4;
        return new(capacity)
        {
            [nameof(SpecVersion)] = SpecVersion,

            [nameof(IsActuallyPrivate)] = IsActuallyPrivate,
            [nameof(RequiredMods)] = RequiredMods.Select(info => info.ToHashtable()).ToIl2CppReferenceArray().Cast<Il2CppSystem.Object>(),
        };

    }

    public RoomRegistrationInfo(IEnumerable<RegistrationInfo> requiredToConnectMods, bool isActuallyPrivate)
    {
        RequiredMods = requiredToConnectMods;
        IsActuallyPrivate = isActuallyPrivate;
    }

    public static RoomRegistrationInfo? ParseFromHashtable(PhotonHashtable sourceTable)
    {
        RoomRegistrationInfo? info;
        TryParseFromHashtable(sourceTable, out info);
        return info;
    }

    public static bool TryParseFromHashtable(PhotonHashtable sourceTable, out RoomRegistrationInfo roomRegistrationInfo)
    {

        roomRegistrationInfo = null!;
        bool isActuallyPrivate;
        List<RegistrationInfo> requiredToConnectMods = new();

        if (sourceTable.TryGetInt(nameof(SpecVersion), out var specVersion))
        {
            if (specVersion != SpecVersion)
                return false;
        }
        else return false;

        if (sourceTable.TryGetBool(nameof(IsActuallyPrivate), out var isPrivateValue))
            isActuallyPrivate = isPrivateValue;
        else return false;


        if (sourceTable.TryGetValue(nameof(RequiredMods), out var requiredModsValue))
        {
            var requiredMods = requiredModsValue.TryCast<Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<PhotonHashtable>>();
            if (requiredMods != null)
            {

                AirframeAPI_Core.Logger.Msg("iterating room list");
                requiredToConnectMods.EnsureCapacity(requiredMods.Length);
                foreach (PhotonHashtable modInfoTable in requiredMods)
                {
                    if (RegistrationInfo.TryFromHashtable(modInfoTable, out var modInfo))
                        if (modInfo.IsValid)
                            requiredToConnectMods.Add(modInfo);
                }
            }
            else return false;
        }
        else return false;

        roomRegistrationInfo = new(requiredToConnectMods, isActuallyPrivate);
        return true;
    }
}
