using System.Diagnostics.CodeAnalysis;
namespace AirframeAPI.Registration;

[System.Flags]
public enum ModTags : UInt32
{
    ///<summary>All unregistered mods will be tagged with this</summary>
    ///<remarks>Being tagged with Unspecified triggers the fail safe</remarks
    Unspecified = 0,

    ///<summary>Mods tagged with this should be mods that are required in order to join rooms with them installed</summary>
    ///<remarks>Any mod that could cause a desync by altering game mechanics should be tagged with this</remarks>
    IsRequiredToJoin = 1 << 0,

    ///<summary>Mods that implement this tag will not be prevented from joining rooms that are not modded (or just dont have mod installed)</summary>
    ///<remarks>Summary is only true if every installed mod implements this tag</remarks>
    CanJoinVanilla = 1 << 1,

    ///<summary>Mods tagged with this should be entirely inert to vanilla clients (an example being libraries or asset replacers) </summary>
    ///<remarks>Is also functionally equivalent to only being tagged CanJoinVanilla</remarks>
    ///<remarks>Triggers the fail-safe if also tagged with `IsRequiredToJoin` </remarks>
    IsLocalClientOnly = 1 << 2 | CanJoinVanilla,

    ///<summary>Mods with functionality for disabling themselves should be tagged with this</summary>
    ///<remarks>Mods with this tag MUST implement AirframeAPI.Interfaces.IDisableable</remarks>
    CanBeDisabled = 1 << 3, // | CanJoinVanilla, /// Will eventuatally, make any disablable mods auto be disabled when in vanilla rooms

    ///<summary>Mods tagged with this will trigger the fail safe </summary>
    ///<remarks>If a mod wants the fail-safe, use this over tagging with reserved</remarks>
    DesiresFailSafe = 1 << 4 | IsRequiredToJoin,

    ///<summary>Reserved, Do not use</summary>
    ///<remarks>Mods tagged with this will trigger the fail safe </remarks>
    Reserved = (UInt32.MaxValue >> 6) << 6,
}


