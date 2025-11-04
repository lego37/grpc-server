namespace System.Net.Sockets;

public struct UdpReceiveResult : IEquatable<UdpReceiveResult>
{
	private Byte[] m_buffer; //Field offset: 0x0
	private IPEndPoint m_remoteEndPoint; //Field offset: 0x8

	public Byte[] Buffer
	{
		 get { } //Length: 4
	}

	public UdpReceiveResult(Byte[] buffer, IPEndPoint remoteEndPoint) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(UdpReceiveResult other) { }

	public Byte[] get_Buffer() { }

	public virtual int GetHashCode() { }

}

