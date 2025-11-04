namespace Grpc.Core;

public class AuthContext
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<List`1<AuthProperty>, IEnumerable`1<AuthProperty>> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<AuthProperty> <get_Properties>b__10_0(List<AuthProperty> v) { }

	}

	private string peerIdentityPropertyName; //Field offset: 0x10
	private Dictionary<String, List`1<AuthProperty>> properties; //Field offset: 0x18

	public bool IsPeerAuthenticated
	{
		 get { } //Length: 9
	}

	public IEnumerable<AuthProperty> PeerIdentity
	{
		 get { } //Length: 116
	}

	public string PeerIdentityPropertyName
	{
		 get { } //Length: 5
	}

	public IEnumerable<AuthProperty> Properties
	{
		 get { } //Length: 407
	}

	public AuthContext(string peerIdentityPropertyName, Dictionary<String, List`1<AuthProperty>> properties) { }

	public IEnumerable<AuthProperty> FindPropertiesByName(string propertyName) { }

	public bool get_IsPeerAuthenticated() { }

	public IEnumerable<AuthProperty> get_PeerIdentity() { }

	public string get_PeerIdentityPropertyName() { }

	public IEnumerable<AuthProperty> get_Properties() { }

}

