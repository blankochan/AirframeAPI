
namespace AirframeAPI.Registration;

///<summary>Specifies the </summary>
[AttributeUsage(AttributeTargets.Assembly)]
public class AirframeModTagsAttribute : System.Attribute
{
    public ModTags Tags { get; init; }
    public Type MelonType { get; init; }
    public VersionPreference VersionPreference { get; init; }

    public AirframeModTagsAttribute(Type melonType, ModTags tags, VersionPreference versionPreference = VersionPreference.Same)
    {
        Tags = tags;
        MelonType = melonType;
        VersionPreference = versionPreference;
    }

}
