namespace Steamworks.Data;

public struct Socket
{
	internal uint Id; //Field offset: 0x0

	public SocketManager Manager
	{
		 get { } //Length: 79
		 set { } //Length: 95
	}

	public bool Close() { }

	public SocketManager get_Manager() { }

	public static Socket op_Implicit(uint value) { }

	public static uint op_Implicit(Socket value) { }

	public void set_Manager(SocketManager value) { }

	public virtual string ToString() { }

}

