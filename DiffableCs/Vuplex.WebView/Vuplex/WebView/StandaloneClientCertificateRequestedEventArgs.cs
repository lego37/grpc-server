namespace Vuplex.WebView;

public class StandaloneClientCertificateRequestedEventArgs : EventArgs
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MessageCertificate, StandaloneX509Certificate> <>9__0_0; //Field offset: 0x8
		public static Func<StandaloneX509Certificate, String> <>9__6_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal StandaloneX509Certificate <.ctor>b__0_0(MessageCertificate c) { }

		internal string <ToString>b__6_0(StandaloneX509Certificate c) { }

	}

	public readonly StandaloneX509Certificate[] Certificates; //Field offset: 0x10
	public readonly string Host; //Field offset: 0x18
	public readonly int Port; //Field offset: 0x20
	public readonly bool IsProxy; //Field offset: 0x24
	public readonly Action<StandaloneX509Certificate> Select; //Field offset: 0x28

	private StandaloneClientCertificateRequestedEventArgs(CertificateRequestedMessage message, Action<StandaloneX509Certificate> selectCallback) { }

	internal static StandaloneClientCertificateRequestedEventArgs FromMessageJson(string serializedMessage, Action<StandaloneX509Certificate> selectCallback) { }

	public virtual string ToString() { }

}

