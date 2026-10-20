namespace Uncapped.Extensions;

public static class MathfExtensions
{
	internal static class CRC32
	{
		private static readonly UInt32[] Crc32Table; //Field offset: 0x0

		private static CRC32() { }

		public static uint Crc32(uint crc, Byte[] buf) { }

	}


	public static void HashCombine(ref uint seed, uint v) { }

	public static float Normalize(float value, float oldmin, float oldmax, float newmin = 0, float newmax = 1) { }

}

