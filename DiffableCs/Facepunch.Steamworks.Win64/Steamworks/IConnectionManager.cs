namespace Steamworks;

public interface IConnectionManager
{

	public void OnConnected(ConnectionInfo info) { }

	public void OnConnecting(ConnectionInfo info) { }

	public void OnDisconnected(ConnectionInfo info) { }

	public void OnMessage(IntPtr data, int size, long messageNum, long recvTime, int channel) { }

}

