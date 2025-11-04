namespace Uncapped;

public static class SteamUtil
{
	public static readonly Color32[] WatermarkColorTable; //Field offset: 0x0

	private static SteamUtil() { }

	public static Texture2D FlipTexture(Texture2D original) { }

	public static bool IsValidColor(Color32 color) { }

	public static Texture2D MakeTextureFromRGBA(Image image) { }

	public static uint To32BitSteamId(ulong steamId64) { }

	public static ulong To64BitSteamId(uint steamId32) { }

	public static Color[] ToWatermark(uint steamId32) { }

	public static Color32 ToWatermarkColor(uint steamId32, int pos) { }

	public static bool TryParse32BitSteamIdAsHex(string hex, out uint steamId32) { }

	public static bool TryParse64BitSteamIdAsHex(string hex, out ulong steamId64) { }

	public static bool TryReadWatermark(Color[] watermark, out uint steamId32) { }

}

