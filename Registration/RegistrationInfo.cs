using System.Text.RegularExpressions;
using Il2CppPhoton.Client;
using MelonLoader;
using Semver;
using Il2Cpp;

namespace AirframeAPI.Registration;

public record RegistrationInfo
{
    public string Name;
    public string Author;
    public string Version;
    public string Hash;

    public string? DownloadLink;

    public ModTags Tags = ModTags.Unspecified;
    public VersionPreference VersionPreference = VersionPreference.Same;


    public bool IsLocal = true;
    public bool IsValid => CheckValidity(out _);

    public MelonBase? Melon { get; private set; }

    public RegistrationInfo()
    {
        Name = "Unknown";
        Author = "Unknown";
        Version = "0.0.0";
        Hash = "Unknown";
    }

    ///<summary>Uses the VersionPreference to check compatiblity</summary>
    public bool CheckCompatibility(RegistrationInfo remoteMod)
    {
        switch (VersionPreference)
        {
            case VersionPreference.Any:
                return true;
            case VersionPreference.Same:
                return this.Version == remoteMod.Version;
            case VersionPreference.SameOrNewer:
                return SemVersion.Parse(this.Version) >= SemVersion.Parse(remoteMod.Version);
            case VersionPreference.SameOrOlder:
                return SemVersion.Parse(this.Version) <= SemVersion.Parse(remoteMod.Version);
            case VersionPreference.ExactHash:
                return this.Hash == remoteMod.Hash;
            default:
                return false;
        }
    }

    /// <returns>true if validiation passed</returns>
    public bool CheckValidity(out string RejectionReason)
    {
        if (Name.Length > 128)
        {
            RejectionReason = "Name over 128 characters";
            return false;
        }

        if (Author.Length > 128)
        {
            RejectionReason = "Author over 128 characters";
            return false;
        }

        if (Version.Length > 32)
        {
            RejectionReason = "Version string over 32 characters";
            return false;
        }

        if (DownloadLink != null)
            if (DownloadLink.Length > 512)
            {
                RejectionReason = "DownloadLink over 512 characters";
                return false;
            }

        if (Hash.Length != 64)
        {
            RejectionReason = "Invalid Hash";
            return false;
        }

        if (!Regex.IsMatch(Name, RegistrationAPI.AlphanumericRegex))
        {
            RejectionReason = $"Name does not match '{RegistrationAPI.AlphanumericRegex}'";
            return false;
        }

        if (!SemVersion.TryParse(Version, out _))
        {
            RejectionReason = "Version string is not valid semvar";
            return false;
        }
        if (!Enum.IsDefined<VersionPreference>(VersionPreference))
        {
            RejectionReason = "Invalid VersionPreference";
            return false;
        }

        RejectionReason = null!;
        return true;
    }

    internal static RegistrationInfo FromMelon(MelonBase melon, ModTags tags, VersionPreference versionPref = VersionPreference.Same)
    {
        MelonInfoAttribute melonInfo = melon.Info;
        return new()
        {
            Name = melonInfo.Name,
            Author = melonInfo.Author,
            Version = melonInfo.Version,
            Hash = melon.MelonAssembly.Hash,
            DownloadLink = melonInfo.DownloadLink,
            Tags = tags,
            VersionPreference = versionPref,
            IsLocal = true,
            Melon = melon,
        };

    }

    public PhotonHashtable ToHashtable()
    {

        const int capacity = 6;
        PhotonHashtable table = new(capacity)
        {
            [nameof(Name)] = this.Name,
            [nameof(Author)] = this.Author,
            [nameof(Version)] = this.Version,
            [nameof(Hash)] = this.Hash,

            [nameof(Tags)] = (int)Tags,
            [nameof(VersionPreference)] = (int)VersionPreference, // I would love to limit this to a byte but theres not a cleam way to TryGetByte
        };

        if (this.DownloadLink != null)
            table[nameof(RegistrationInfo.DownloadLink)] = this.DownloadLink;


        return table;
    }

    /// <remarks>Caller is expected to check the return's validity</remarks>
    /// <see cref="AirframeAPI.Registration.RegistrationInfo.IsValid"/>
    public static RegistrationInfo? FromHashtable(PhotonHashtable table)
    {
        TryFromHashtable(table, out var registrationInfo);
        return registrationInfo;
    }

    /// <remarks>Caller is expected to check <paramref name="registrationInfo"/>'s validity</remarks>
    /// <see cref="AirframeAPI.Registration.RegistrationInfo.IsValid"/>
    public static bool TryFromHashtable(PhotonHashtable table, out RegistrationInfo registrationInfo)
    {
        registrationInfo = null!;
        string name;
        string author;
        string version;
        string hash;

        string? downloadLink;

        ModTags tags;
        VersionPreference versionPref;

        // all of this should instead of converting the Il2CppObject's to strings
        // should instead check if they are strings with the `is` operator
        if (table.TryGetValue(nameof(RegistrationInfo.Name), out var nameValue))
            name = nameValue.ToString();
        else return false;

        if (table.TryGetValue(nameof(RegistrationInfo.Author), out var authorValue))
            author = authorValue.ToString();
        else return false;

        if (table.TryGetValue(nameof(RegistrationInfo.Version), out var versionValue))
            version = versionValue.ToString();
        else return false;

        if (table.TryGetValue(nameof(RegistrationInfo.Hash), out var hashValue))
            hash = hashValue.ToString();
        else return false;

        if (table.TryGetValue(nameof(RegistrationInfo.DownloadLink), out var downloadLinkValue))
            downloadLink = downloadLinkValue.ToString();
        else downloadLink = null;

        if (table.TryGetInt(nameof(RegistrationInfo.Tags), out var tagsValue))
            tags = (ModTags)tagsValue;
        else return false;

        if (table.TryGetInt(nameof(RegistrationInfo.VersionPreference), out var versionPrefValue))
            versionPref = (VersionPreference)versionPrefValue;
        else return false;


        registrationInfo = new()
        {
            Name = name,
            Author = author,
            Version = version,
            Hash = hash,
            DownloadLink = downloadLink,
            Tags = tags,
            VersionPreference = versionPref,
            IsLocal = false,
        };

        return true;


    }
}
