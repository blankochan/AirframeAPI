using Il2CppPhoton.Realtime;
namespace AirframeAPI.Features;

public static partial class Utilities
{

    public static class Events
    {

        public static event Action<Room>? OnEnteredRoom;
        public static event Action? MainMenuLoaded;

        internal static void InvokeOnEnteredRoom(Room room) => OnEnteredRoom?.Invoke(room);
        internal static void InvokeMainMenuLoaded() => MainMenuLoaded?.Invoke();

    }
}
