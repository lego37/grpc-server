namespace System.Net.Sockets;

public class UdpClient : IDisposable
{
	private Socket m_ClientSocket; //Field offset: 0x10
	private bool m_Active; //Field offset: 0x18
	private Byte[] m_Buffer; //Field offset: 0x20
	private AddressFamily m_Family; //Field offset: 0x28
	private bool m_CleanedUp; //Field offset: 0x2C
	private bool m_IsBroadcast; //Field offset: 0x2D

	public Socket Client
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public UdpClient() { }

	public UdpClient(AddressFamily family) { }

	[CompilerGenerated]
	private IAsyncResult <ReceiveAsync>b__65_0(AsyncCallback callback, object state) { }

	[CompilerGenerated]
	private UdpReceiveResult <ReceiveAsync>b__65_1(IAsyncResult ar) { }

	public IAsyncResult BeginReceive(AsyncCallback requestCallback, object state) { }

	public IAsyncResult BeginSend(Byte[] datagram, int bytes, IPEndPoint endPoint, AsyncCallback requestCallback, object state) { }

	public IAsyncResult BeginSend(Byte[] datagram, int bytes, AsyncCallback requestCallback, object state) { }

	private void CheckForBroadcast(IPAddress ipAddress) { }

	public void Connect(IPEndPoint endPoint) { }

	private void createClientSocket() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public Byte[] EndReceive(IAsyncResult asyncResult, ref IPEndPoint remoteEP) { }

	public int EndSend(IAsyncResult asyncResult) { }

	private void FreeResources() { }

	public Socket get_Client() { }

	private static bool IsBroadcast(IPAddress address) { }

	public Task<UdpReceiveResult> ReceiveAsync() { }

	public Task<Int32> SendAsync(Byte[] datagram, int bytes) { }

	public void set_Client(Socket value) { }

}

