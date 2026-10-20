namespace Steamworks.Data;

public struct Connection : IEquatable<Connection>
{
	[CompilerGenerated]
	private uint <Id>k__BackingField; //Field offset: 0x0

	public string ConnectionName
	{
		 get { } //Length: 148
		 set { } //Length: 255
	}

	public uint Id
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public long UserData
	{
		 get { } //Length: 213
		 set { } //Length: 228
	}

	public Result Accept() { }

	public bool Close(bool linger = false, int reasonCode = 0, string debugString = "Closing Connection") { }

	public Result ConfigureConnectionLanes(Int32[] lanePriorities, UInt16[] laneWeights) { }

	public string DetailedStatus() { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(Connection other) { }

	public Result Flush() { }

	public string get_ConnectionName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Id() { }

	public long get_UserData() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Connection value1, Connection value2) { }

	public static uint op_Implicit(Connection value) { }

	public static Connection op_Implicit(uint value) { }

	public static bool op_Inequality(Connection value1, Connection value2) { }

	public ConnectionStatus QuickStatus() { }

	public Result SendMessage(IntPtr ptr, int size, SendType sendType = 8, ushort laneIndex = 0) { }

	public Result SendMessage(Byte[] data, SendType sendType = 8, ushort laneIndex = 0) { }

	public Result SendMessage(Byte[] data, int offset, int length, SendType sendType = 8, ushort laneIndex = 0) { }

	public Result SendMessage(string str, SendType sendType = 8, ushort laneIndex = 0) { }

	public void set_ConnectionName(string value) { }

	[CompilerGenerated]
	public void set_Id(uint value) { }

	public void set_UserData(long value) { }

	public virtual string ToString() { }

}

