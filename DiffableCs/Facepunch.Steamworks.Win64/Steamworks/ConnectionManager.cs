namespace Steamworks;

public class ConnectionManager
{
	[CompilerGenerated]
	private IConnectionManager <Interface>k__BackingField; //Field offset: 0x10
	public Connection Connection; //Field offset: 0x18
	[CompilerGenerated]
	private ConnectionInfo <ConnectionInfo>k__BackingField; //Field offset: 0x20
	public bool Connected; //Field offset: 0x2D8
	public bool Connecting; //Field offset: 0x2D9

	public internal ConnectionInfo ConnectionInfo
	{
		[CompilerGenerated]
		 get { } //Length: 144
		[CompilerGenerated]
		internal set { } //Length: 210
	}

	public string ConnectionName
	{
		 get { } //Length: 11
		 set { } //Length: 12
	}

	public IConnectionManager Interface
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public long UserData
	{
		 get { } //Length: 11
		 set { } //Length: 12
	}

	public ConnectionManager() { }

	public void Close(bool linger = false, int reasonCode = 0, string debugString = "Closing Connection") { }

	[CompilerGenerated]
	public ConnectionInfo get_ConnectionInfo() { }

	public string get_ConnectionName() { }

	[CompilerGenerated]
	public IConnectionManager get_Interface() { }

	public long get_UserData() { }

	public override void OnConnected(ConnectionInfo info) { }

	public override void OnConnecting(ConnectionInfo info) { }

	public override void OnConnectionChanged(ConnectionInfo info) { }

	public override void OnDisconnected(ConnectionInfo info) { }

	public override void OnMessage(IntPtr data, int size, long messageNum, long recvTime, int channel) { }

	public int Receive(int bufferSize = 32, bool receiveToEnd = true) { }

	internal void ReceiveMessage(ref NetMsg* msg) { }

	public void SendMessages(Connection[] connections, int connectionCount, IntPtr ptr, int size, SendType sendType = 8, Result[] results = null) { }

	public void SendMessages(Connection[] connections, int connectionCount, Byte[] data, SendType sendType = 8, Result[] results = null) { }

	public void SendMessages(Connection[] connections, int connectionCount, Byte[] data, int offset, int length, SendType sendType = 8, Result[] results = null) { }

	public void SendMessages(Connection[] connections, int connectionCount, string str, SendType sendType = 8, Result[] results = null) { }

	[CompilerGenerated]
	internal void set_ConnectionInfo(ConnectionInfo value) { }

	public void set_ConnectionName(string value) { }

	[CompilerGenerated]
	public void set_Interface(IConnectionManager value) { }

	public void set_UserData(long value) { }

	public virtual string ToString() { }

}

