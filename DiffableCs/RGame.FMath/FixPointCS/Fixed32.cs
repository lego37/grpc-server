namespace FixPointCS;

public static class Fixed32
{
	public const int Shift = 16; //Field offset: 0x0
	private const int RCP_LN2 = 94548; //Field offset: 0x0
	public const int MaxValue = 2147483647; //Field offset: 0x0
	public const int MinValue = -2147483648; //Field offset: 0x0
	public const int E = 178145; //Field offset: 0x0
	public const int PiHalf = 102943; //Field offset: 0x0
	public const int Pi2 = 411774; //Field offset: 0x0
	public const int Pi = 205887; //Field offset: 0x0
	private const int RCP_LOG2_E = 45426; //Field offset: 0x0
	public const int Half = 32768; //Field offset: 0x0
	public const int Three = 196608; //Field offset: 0x0
	public const int Two = 131072; //Field offset: 0x0
	public const int One = 65536; //Field offset: 0x0
	public const int Neg1 = -65536; //Field offset: 0x0
	public const int Zero = 0; //Field offset: 0x0
	public const int IntegerMask = -65536; //Field offset: 0x0
	public const int FractionMask = 65535; //Field offset: 0x0
	public const int Four = 262144; //Field offset: 0x0
	private const int RCP_TWO_PI = 683565276; //Field offset: 0x0

	public static int Abs(int x) { }

	public static int Acos(int x) { }

	public static int AcosFast(int x) { }

	public static int AcosFastest(int x) { }

	public static int Acot(int x) { }

	public static int AcotFast(int x) { }

	public static int AcotFastest(int x) { }

	public static int Add(int a, int b) { }

	public static int Asin(int x) { }

	public static int AsinFast(int x) { }

	public static int AsinFastest(int x) { }

	public static int Atan(int x) { }

	public static int Atan2(int y, int x) { }

	private static int Atan2Div(int y, int x) { }

	private static int Atan2DivFast(int y, int x) { }

	private static int Atan2DivFastest(int y, int x) { }

	public static int Atan2Fast(int y, int x) { }

	public static int Atan2Fastest(int y, int x) { }

	public static int AtanFast(int x) { }

	public static int AtanFastest(int x) { }

	public static int Ceil(int x) { }

	public static int CeilToInt(int v) { }

	public static int Clamp(int a, int min, int max) { }

	public static int Cos(int x) { }

	public static int CosFast(int x) { }

	public static int CosFastest(int x) { }

	public static int Cot(int x) { }

	public static int CotFast(int x) { }

	public static int CotFastest(int x) { }

	public static int Div(int a, int b) { }

	public static int DivFast(int a, int b) { }

	public static int DivFastest(int a, int b) { }

	public static int DivPrecise(int a, int b) { }

	public static int Exp(int x) { }

	public static int Exp2(int x) { }

	public static int Exp2Fast(int x) { }

	public static int Exp2Fastest(int x) { }

	public static int ExpFast(int x) { }

	public static int ExpFastest(int x) { }

	public static int Fract(int x) { }

	public static int FromDouble(double v) { }

	public static int FromFloat(float v) { }

	public static int FromInt(int v) { }

	public static int FromUInt(uint v) { }

	public static int Lerp(int a, int b, int t) { }

	public static int Log(int x) { }

	public static int Log2(int x) { }

	public static int Log2Fast(int x) { }

	public static int Log2Fastest(int x) { }

	public static int LogFast(int x) { }

	public static int LogFastest(int x) { }

	public static int Max(int a, int b) { }

	public static int Min(int a, int b) { }

	public static int Mod(int a, int b) { }

	public static int Mul(int a, int b) { }

	public static int Nabs(int x) { }

	private static int Nlz(uint x) { }

	public static int Pow(int x, int exponent) { }

	public static int PowFast(int x, int exponent) { }

	public static int PowFastest(int x, int exponent) { }

	public static int Rcp(int x) { }

	public static int RcpFast(int x) { }

	public static int RcpFastest(int x) { }

	public static int Round(int x) { }

	public static int RoundToInt(int v) { }

	public static int RSqrt(int x) { }

	public static int RSqrtFast(int x) { }

	public static int RSqrtFastest(int x) { }

	public static int Sign(int x) { }

	public static int Sin(int x) { }

	public static int SinFast(int x) { }

	public static int SinFastest(int x) { }

	public static int Sqrt(int x) { }

	public static int SqrtFast(int x) { }

	public static int SqrtFastest(int x) { }

	public static int SqrtPrecise(int a) { }

	public static int Sub(int a, int b) { }

	public static int Tan(int x) { }

	public static int TanFast(int x) { }

	public static int TanFastest(int x) { }

	public static double ToDouble(int v) { }

	public static float ToFloat(int v) { }

	public static string ToString(int v) { }

	public static int Truncate(int x) { }

	public static int TruncateToInt(int v) { }

	private static int UnitSin(int z) { }

	private static int UnitSinFast(int z) { }

	private static int UnitSinFastest(int z) { }

}

