namespace Steamworks;

public struct AnalogState
{
	public InputSourceMode EMode; //Field offset: 0x0
	public float X; //Field offset: 0x4
	public float Y; //Field offset: 0x8
	internal byte BActive; //Field offset: 0xC

	public bool Active
	{
		 get { } //Length: 8
	}

	public bool get_Active() { }

}

