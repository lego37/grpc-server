namespace Steamworks;

public struct DigitalState
{
	internal byte BState; //Field offset: 0x0
	internal byte BActive; //Field offset: 0x1

	public bool Active
	{
		 get { } //Length: 8
	}

	public bool Pressed
	{
		 get { } //Length: 7
	}

	public bool get_Active() { }

	public bool get_Pressed() { }

}

