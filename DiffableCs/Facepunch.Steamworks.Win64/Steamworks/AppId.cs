namespace Steamworks;

public struct AppId
{
	public uint Value; //Field offset: 0x0

	public static AppId op_Implicit(uint value) { }

	public static AppId op_Implicit(int value) { }

	public static uint op_Implicit(AppId value) { }

	public virtual string ToString() { }

}

