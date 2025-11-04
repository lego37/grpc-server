namespace Grpc.Core;

public class ServerPort
{
	public const int PickUnused = 0; //Field offset: 0x0
	private readonly string host; //Field offset: 0x10
	private readonly int port; //Field offset: 0x18
	private readonly ServerCredentials credentials; //Field offset: 0x20
	private readonly int boundPort; //Field offset: 0x28

	public int BoundPort
	{
		 get { } //Length: 4
	}

	public ServerCredentials Credentials
	{
		 get { } //Length: 5
	}

	public string Host
	{
		 get { } //Length: 5
	}

	public int Port
	{
		 get { } //Length: 4
	}

	public ServerPort(string host, int port, ServerCredentials credentials) { }

	internal ServerPort(ServerPort serverPort, int boundPort) { }

	public int get_BoundPort() { }

	public ServerCredentials get_Credentials() { }

	public string get_Host() { }

	public int get_Port() { }

}

