namespace Steamworks;

internal static class Epoch
{
	private static readonly DateTime epoch; //Field offset: 0x0

	public static int Current
	{
		 get { } //Length: 274
	}

	private static Epoch() { }

	public static uint FromDateTime(DateTime dt) { }

	public static int get_Current() { }

	public static DateTime ToDateTime(decimal unixTime) { }

}

