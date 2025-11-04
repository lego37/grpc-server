namespace Steamworks;

public class SteamServerClass : SteamClass
{
	internal static SteamInterface Interface; //Field offset: 0x0

	public SteamServerClass`1() { }

	internal virtual void DestroyInterface(bool server) { }

	internal virtual bool InitializeInterface(bool server) { }

	internal override void SetInterface(bool server, SteamInterface iface) { }

}

