namespace AirframeAPI.Interfaces;

public interface IDisableable
{
    public bool Enabled { get; }

    ///<returns> returns false if the mod could not be disabled </returns>
    public bool Disable();

    ///<returns> returns false if the mod could not be enabled</returns>
    public bool Enable();
}

