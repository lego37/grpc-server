namespace Steamworks;

public abstract class SteamClass
{

	protected SteamClass() { }

	internal abstract void DestroyInterface(bool server) { }

	internal abstract bool InitializeInterface(bool server) { }

}

