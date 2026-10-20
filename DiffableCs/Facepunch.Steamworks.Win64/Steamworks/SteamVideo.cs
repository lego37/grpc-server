namespace Steamworks;

public class SteamVideo : SteamClientClass<SteamVideo>
{

	internal static ISteamVideo Internal
	{
		internal get { } //Length: 153
	}

	public static bool IsBroadcasting
	{
		 get { } //Length: 167
	}

	public static int NumViewers
	{
		 get { } //Length: 171
	}

	public SteamVideo() { }

	internal static ISteamVideo get_Internal() { }

	public static bool get_IsBroadcasting() { }

	public static int get_NumViewers() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents() { }

}

