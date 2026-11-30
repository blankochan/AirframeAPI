namespace AirframeAPI.Registration;

public enum VersionPreference : int // Would be byte, but hashtables make it hard to nab bytes
{
    Same,
    SameOrNewer,
    SameOrOlder,
    ExactHash,
    Any,
}
