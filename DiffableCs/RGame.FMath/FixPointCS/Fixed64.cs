namespace FixPointCS;

public static class Fixed64
{
	public const int Shift = 32; //Field offset: 0x0
	private const long RCP_LN2 = 6196328018; //Field offset: 0x0
	public const long MaxValue = 9223372036854775807; //Field offset: 0x0
	public const long MinValue = -9223372036854775808; //Field offset: 0x0
	public const long E = 11674931555; //Field offset: 0x0
	public const long PiHalf = 6746518852; //Field offset: 0x0
	public const long Pi2 = 26986075409; //Field offset: 0x0
	public const long Pi = 13493037705; //Field offset: 0x0
	private const long RCP_LOG2_E = 2977044471; //Field offset: 0x0
	public const long Half = 2147483648; //Field offset: 0x0
	public const long Three = 12884901888; //Field offset: 0x0
	public const long Two = 8589934592; //Field offset: 0x0
	public const long One = 4294967296; //Field offset: 0x0
	public const long Neg1 = -4294967296; //Field offset: 0x0
	public const long Zero = 0; //Field offset: 0x0
	public const long IntegerMask = -4294967296; //Field offset: 0x0
	public const long FractionMask = 4294967295; //Field offset: 0x0
	public const long Four = 17179869184; //Field offset: 0x0
	private const int RCP_HALF_PI = 683565276; //Field offset: 0x0

	public static long Abs(long x) { }

	public static long Acos(long x) { }

	public static long AcosFast(long x) { }

	public static long AcosFastest(long x) { }

	public static long Acot(long x) { }

	public static long AcotFast(long x) { }

	public static long AcotFastest(long x) { }

	public static long Add(long a, long b) { }

	public static long Asin(long x) { }

	public static long AsinFast(long x) { }

	public static long AsinFastest(long x) { }

	public static long Atan(long x) { }

	public static long Atan2(long y, long x) { }

	private static int Atan2Div(long y, long x) { }

	private static int Atan2DivFast(long y, long x) { }

	private static int Atan2DivFastest(long y, long x) { }

	public static long Atan2Fast(long y, long x) { }

	public static long Atan2Fastest(long y, long x) { }

	public static long AtanFast(long x) { }

	public static long AtanFastest(long x) { }

	public static long Ceil(long x) { }

	public static int CeilToInt(long v) { }

	public static long Clamp(long a, long min, long max) { }

	public static long Cos(long x) { }

	public static long CosFast(long x) { }

	public static long CosFastest(long x) { }

	public static long Cot(long x) { }

	public static long CotFast(long x) { }

	public static long CotFastest(long x) { }

	public static long Div(long a, long b) { }

	public static long DivFast(long a, long b) { }

	public static long DivFastest(long a, long b) { }

	public static long DivPrecise(long arg_a, long arg_b) { }

	public static long Exp(long x) { }

	public static long Exp2(long x) { }

	public static long Exp2Fast(long x) { }

	public static long Exp2Fastest(long x) { }

	public static long ExpFast(long x) { }

	public static long ExpFastest(long x) { }

	public static long Fract(long x) { }

	public static long FromDouble(double v) { }

	public static long FromFloat(float v) { }

	public static long FromInt(int v) { }

	public static long FromUInt(uint v) { }

	public static long Lerp(long a, long b, long t) { }

	public static long Log(long x) { }

	public static long Log2(long x) { }

	public static long Log2Fast(long x) { }

	public static long Log2Fastest(long x) { }

	public static long LogFast(long x) { }

	public static long LogFastest(long x) { }

	public static long Max(long a, long b) { }

	public static long Min(long a, long b) { }

	public static long Mod(long a, long b) { }

	public static long Mul(long a, long b) { }

	private static long MulIntLongLong(int a, long b) { }

	private static int MulIntLongLow(int a, long b) { }

	public static long Nabs(long x) { }

	private static int Nlz(ulong x) { }

	public static long Pow(long x, long exponent) { }

	public static long PowFast(long x, long exponent) { }

	public static long PowFastest(long x, long exponent) { }

	public static long Rcp(long x) { }

	public static long RcpFast(long x) { }

	public static long RcpFastest(long x) { }

	public static long Round(long x) { }

	public static int RoundToInt(long v) { }

	public static long RSqrt(long x) { }

	public static long RSqrtFast(long x) { }

	public static long RSqrtFastest(long x) { }

	public static int Sign(long x) { }

	public static long Sin(long x) { }

	public static long SinFast(long x) { }

	public static long SinFastest(long x) { }

	public static long Sqrt(long x) { }

	public static long SqrtFast(long x) { }

	public static long SqrtFastest(long x) { }

	public static long SqrtPrecise(long a) { }

	public static long Sub(long a, long b) { }

	public static long Tan(long x) { }

	public static long TanFast(long x) { }

	public static long TanFastest(long x) { }

	public static double ToDouble(long v) { }

	public static float ToFloat(long v) { }

	public static string ToString(long v) { }

	public static long Truncate(long x) { }

	public static int TruncateToInt(long v) { }

	private static int UnitSin(int z) { }

	private static int UnitSinFast(int z) { }

	private static int UnitSinFastest(int z) { }

}

