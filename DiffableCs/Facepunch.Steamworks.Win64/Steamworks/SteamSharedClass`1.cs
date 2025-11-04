namespace Steamworks;

public class SteamSharedClass : SteamClass
{
	internal static SteamInterface InterfaceClient; //Field offset: 0x0
	internal static SteamInterface InterfaceServer; //Field offset: 0x0

	internal static SteamInterface Interface
	{
		internal get { } //Length: 139
	}

	public SteamSharedClass`1() { }

	internal virtual void DestroyInterface(bool server) { }

	internal static SteamInterface get_Interface() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal override void SetInterface(bool server, SteamInterface iface) { }

}

