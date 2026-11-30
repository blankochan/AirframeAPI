using AirframeAPI.Interfaces;
using AirframeAPI.Extensions;
using Il2CppPhoton.Client;
using MelonLoader;

namespace AirframeAPI.Registration;

public static partial class RegistrationAPI
{
    private static Dictionary<string, ModTags> _manualMelonTags = new()
    {
        ["UnityExplorer"] = ModTags.IsLocalClientOnly,
    };

    private static HashSet<string> _registeredMelonHashes = new(capacity: MelonMod.RegisteredMelons.Count);
    private static List<RegistrationInfo> _registeredMods = new(capacity: MelonMod.RegisteredMelons.Count);
    private static List<RegistrationInfo> _disabableMods = new(capacity: MelonMod.RegisteredMelons.Count);
    private static Dictionary<string, MelonBase> _hashToMelon = new(capacity: MelonMod.RegisteredMelons.Count);


    public static IReadOnlyList<RegistrationInfo> RegisteredMods => _registeredMods;
    public static IReadOnlyList<RegistrationInfo> DisableableMods => _disabableMods;

    public const string AlphanumericRegex = "^[a-zA-Z0-9_]*$";

    public static bool FailsafeActive { get; private set; } = false;

    public static void EngageFailsafe(string reason = "Unspecified")
    {
        AirframeAPI_Core.Logger.BigError($"Entering Fail safe because '{reason}'");
        FailsafeActive = true;
    }

    public static List<RegistrationInfo> GetRequiredToJoinMods(bool enabledOnly = true)
    {
        List<RegistrationInfo> mods = new(capacity: _registeredMods.Count);

        foreach (RegistrationInfo modInfo in RegisteredMods)
        {
            if (!modInfo.Tags.HasTag(ModTags.IsRequiredToJoin))
                continue;

            if (enabledOnly)
            {
                if (modInfo.Tags.HasTag(ModTags.CanBeDisabled))
                {
                    MelonBase melon = _hashToMelon[modInfo.Hash];
                    if (melon is IDisableable disableable)
                        if (disableable.Enabled)
                            mods.Add(modInfo);
                }
                else
                    mods.Add(modInfo);
            }
            else
                mods.Add(modInfo);
        }
        return mods;
    }
    internal static RoomRegistrationInfo BuildRoomRegistration(bool isPrivate = false)
    {
        return new(GetRequiredToJoinMods(enabledOnly: true), isPrivate);
    }

    internal static PhotonPlayerRegistrationInfo BuildLocalPlayerRegistration()
    {
        return new(RegisteredMods);
    }

    public static void Register(MelonBase melon, ModTags tags, VersionPreference versionPreference = VersionPreference.Same)
    {
        MelonInfoAttribute melonInfo = melon.Info;
        if (_registeredMelonHashes.Contains(melon.MelonAssembly.Hash)) return;

        if (melon.MelonTypeName != "Mod")
        {
            AirframeAPI_Core.Logger.Warning($"'{melon.Info.Name}' Is a Melon{melon.MelonTypeName} instead of a 'MelonMod'");
        }

        RegistrationInfo registrationInfo = RegistrationInfo.FromMelon(melon, tags, versionPreference);

        if (!registrationInfo.CheckValidity(out var rejectionReason))
            EngageFailsafe($"{melonInfo.Name} could not be validated '{rejectionReason}' ");

        if (registrationInfo.Tags == ModTags.Unspecified)
            EngageFailsafe($"{melonInfo.Name} does not specify its ModTags");
        if (registrationInfo.Tags.HasTag(ModTags.DesiresFailSafe))
            EngageFailsafe($"{melonInfo.Name} has DesiresFailSafe");
        if (registrationInfo.Tags.HasTag(ModTags.Reserved))
            EngageFailsafe($"{melonInfo.Name} has a reserved tag");

        if (registrationInfo.Tags.HasTag(ModTags.IsLocalClientOnly))
            if (registrationInfo.Tags.HasTag(ModTags.IsRequiredToJoin))
                EngageFailsafe($"{melonInfo.Name} is tagged with LocalClientOnly, but also has IsRequiredToJoin");

        if (registrationInfo.Tags.HasTag(ModTags.CanBeDisabled))
            if (melon is not AirframeAPI.Interfaces.IDisableable)
                EngageFailsafe($"{melonInfo.Name} is tagged with CanBeDisabled but does not implement AirframeAPI.Interfaces.IDisableable");
            else
                _disabableMods.Add(registrationInfo);



        _registeredMelonHashes.Add(melon.MelonAssembly.Hash);
        _hashToMelon.Add(melon.MelonAssembly.Hash, melon);
        _registeredMods.Add(registrationInfo);

    }

    internal static void RegisterAttributeBasedMelons()
    /// Register any melons that use the attribute system
    {
        foreach (MelonBase melon in MelonBase.RegisteredMelons)
        {
            if (melon.MelonTypeName != "Mod") continue;
            if (_registeredMelonHashes.Contains(melon.MelonAssembly.Hash)) continue;

            var tagsAttributes = melon.MelonAssembly.Assembly.GetCustomAttributes(false).OfType<AirframeModTagsAttribute>();
            ModTags tags = ModTags.Unspecified;
            VersionPreference versionPreference = VersionPreference.Same;
            if (tagsAttributes.FirstOrDefault(attr => attr!.MelonType == melon.GetType(), defaultValue: null) is AirframeModTagsAttribute modTagsAttr)
            {
                tags = modTagsAttr.Tags;
                versionPreference = modTagsAttr.VersionPreference;
            }
            if (_manualMelonTags.TryGetValue(melon.Info.Name, out var manualTags))
                tags = manualTags;

            Register(melon, tags, versionPreference);

        }
    }
}
