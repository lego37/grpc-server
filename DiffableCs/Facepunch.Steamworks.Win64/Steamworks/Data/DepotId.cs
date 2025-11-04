namespace Steamworks.Data;

public struct DepotId
{
	public uint Value; //Field offset: 0x0

	public static DepotId op_Implicit(uint value) { }

	public static DepotId op_Implicit(int value) { }

	public static uint op_Implicit(DepotId value) { }

	public virtual string ToString() { }

}

