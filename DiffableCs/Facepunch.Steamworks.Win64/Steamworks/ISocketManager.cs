namespace Steamworks;

public interface ISocketManager
{

	public void OnConnected(Connection connection, ConnectionInfo info) { }

	public void OnConnecting(Connection connection, ConnectionInfo info) { }

	public void OnDisconnected(Connection connection, ConnectionInfo info) { }

	public void OnMessage(Connection connection, NetIdentity identity, IntPtr data, int size, long messageNum, long recvTime, int channel) { }

}

