using AirframeAPI.Extensions;
using Il2CppPhoton.Client;

namespace AirframeAPI.Registration;

public record PhotonPlayerRegistrationInfo
{

    public const byte SpecVersion = 1;
    public const string API_Version = BuildInfo.Version;

    public IEnumerable<RegistrationInfo> Mods;

    public PhotonPlayerRegistrationInfo(IEnumerable<RegistrationInfo> mods)
    {
        Mods = mods;
    }

    public PhotonHashtable ToHashtable()
    /// The schema for the local player properties should be as follows
    /// LocalPlayer.CustomProperties Root (HashTable) ->
    ///   AirframeAPI (HashTable) ->
    ///     SpecVersion (int) = 1
    ///     API_Version (String) = "1.0.0" // Or whatever the inital version is
    ///     Mods (ReferenceArray<HashTable>) ->
    ///       ModA (RegistrationInfo As a HashTable)
    ///       ModB (RegistrationInfo As a HashTable)
    ///       ModC (RegistrationInfo As a HashTable)
    {
        const int capacity = 3;
        return new(capacity)
        {
            [nameof(SpecVersion)] = SpecVersion,
            [nameof(API_Version)] = API_Version,

            [nameof(Mods)] = Mods.Select(info => info.ToHashtable()).ToIl2CppReferenceArray().Cast<Il2CppSystem.Object>(),
        };

    }
}
