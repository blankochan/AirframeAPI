using AirframeAPI.Registration;

namespace AirframeAPI.Extensions;

public static class EnumExtensions
{
    public static bool HasTag(this ModTags sourceTags, ModTags tag) => (sourceTags & tag) == tag;
    public static bool DoesNotHaveTag(this ModTags sourceTags, ModTags tag) => !HasTag(sourceTags, tag);
}
