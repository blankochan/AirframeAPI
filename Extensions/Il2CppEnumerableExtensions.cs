namespace AirframeAPI.Extensions;

public static class Il2CppEnumerableExtensions
{
    public static Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStringArray ToIl2CppStringArray(this IEnumerable<string> strings)
    {
        int stringCount = strings.Count();
        Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStringArray array = new(size: stringCount);

        int strIndex = 0;
        foreach (string str in strings)
        {
            array[strIndex] = str;
            strIndex++;
        }

        return array;
    }

    public static Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<T> ToIl2CppStructArray<T>(this IEnumerable<T> enumerable) where T : unmanaged
    {
        int length = enumerable.Count();
        Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<T> array = new(length);

        int index = 0;
        foreach (T element in enumerable)
        {
            array[index] = element;
            index++;
        }
        return array;
    }

    public static Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> ToIl2CppReferenceArray<T>(this IEnumerable<T> enumerable) where T : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase?
    {
        int length = enumerable.Count();
        Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<T> array = new(length);

        int index = 0;
        foreach (T element in enumerable)
        {
            array[index] = element;
            index++;
        }
        return array;
    }

    public static Il2CppSystem.Collections.Generic.List<T> ToIl2CppList<T>(this IEnumerable<T> items)
    {
        Il2CppSystem.Collections.Generic.List<T> list = new(capacity: items.Count());
        foreach (var i in items) list.Add(i);
        return list;
    }
}
