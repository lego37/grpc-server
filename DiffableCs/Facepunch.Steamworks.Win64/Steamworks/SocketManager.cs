namespace Steamworks;

public class SocketManager
{
	[CompilerGenerated]
	private ISocketManager <Interface>k__BackingField; //Field offset: 0x10
	public HashSet<Connection> Connecting; //Field offset: 0x18
	public HashSet<Connection> Connected; //Field offset: 0x20
	[CompilerGenerated]
	private Socket <Socket>k__BackingField; //Field offset: 0x28
	internal HSteamNetPollGroup pollGroup; //Field offset: 0x2C

	public ISocketManager Interface
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public internal Socket Socket
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public SocketManager() { }

	public bool Close() { }

	[CompilerGenerated]
	public ISocketManager get_Interface() { }

	[CompilerGenerated]
	public Socket get_Socket() { }

	internal void Initialize() { }

	public override void OnConnected(Connection connection, ConnectionInfo info) { }

	public override void OnConnecting(Connection connection, ConnectionInfo info) { }

	public override void OnConnectionChanged(Connection connection, ConnectionInfo info) { }

	public override void OnDisconnected(Connection connection, ConnectionInfo info) { }

	public override void OnMessage(Connection connection, NetIdentity identity, IntPtr data, int size, long messageNum, long recvTime, int channel) { }

	public int Receive(int bufferSize = 32, bool receiveToEnd = true) { }

	internal void ReceiveMessage(IntPtr msgPtr) { }

	[CompilerGenerated]
	public void set_Interface(ISocketManager value) { }

	[CompilerGenerated]
	internal void set_Socket(Socket value) { }

	public virtual string ToString() { }

}

