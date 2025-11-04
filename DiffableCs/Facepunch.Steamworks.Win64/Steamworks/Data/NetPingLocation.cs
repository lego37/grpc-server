namespace Steamworks.Data;

public struct NetPingLocation
{

	public int EstimatePingTo(NetPingLocation target) { }

	public virtual string ToString() { }

	public static Nullable<NetPingLocation> TryParseFromString(string str) { }

}

