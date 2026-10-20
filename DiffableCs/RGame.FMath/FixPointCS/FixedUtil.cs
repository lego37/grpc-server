namespace FixPointCS;

public static class FixedUtil
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<String, String, Int32> <>9__6_0; //Field offset: 0x8
		public static Action<String, String, Int32, Int32> <>9__6_1; //Field offset: 0x10
		public static Action<String, String, Int64> <>9__6_2; //Field offset: 0x18
		public static Action<String, String, Int64, Int64> <>9__6_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__60_0(string funcName, string argName, int argValue) { }

		internal void <.cctor>b__60_1(string funcName, string argName, int argValue1, int argValue2) { }

		internal void <.cctor>b__60_2(string funcName, string argName, long argValue) { }

		internal void <.cctor>b__60_3(string funcName, string argName, long argValue1, long argValue2) { }

		internal void <SetThrowOnInvalidArgument>b__6_0(string funcName, string argName, int argValue) { }

		internal void <SetThrowOnInvalidArgument>b__6_1(string funcName, string argName, int argValue1, int argValue2) { }

		internal void <SetThrowOnInvalidArgument>b__6_2(string funcName, string argName, long argValue) { }

		internal void <SetThrowOnInvalidArgument>b__6_3(string funcName, string argName, long argValue1, long argValue2) { }

	}

	public const MethodImplOptions AggressiveInlining = 256; //Field offset: 0x0
	private static Action<String, String, Int32> InvalidArgumentHandler32; //Field offset: 0x0
	private static Action<String, String, Int32, Int32> InvalidArgumentHandler32_32; //Field offset: 0x8
	private static Action<String, String, Int64> InvalidArgumentHandler64; //Field offset: 0x10
	private static Action<String, String, Int64, Int64> InvalidArgumentHandler64_64; //Field offset: 0x18
	private static readonly Int32[] RcpPoly3Lut4Table; //Field offset: 0x20
	private static readonly Int32[] RcpPoly4Lut8Table; //Field offset: 0x28
	private static readonly Int32[] SqrtPoly3Lut8Table; //Field offset: 0x30
	private static readonly Int32[] RSqrtPoly3Lut16Table; //Field offset: 0x38
	private static readonly Int32[] LogPoly3Lut4Table; //Field offset: 0x40
	private static readonly Int32[] LogPoly3Lut8Table; //Field offset: 0x48
	private static readonly Int32[] LogPoly5Lut8Table; //Field offset: 0x50
	private static readonly Int32[] Log2Poly4Lut4Table; //Field offset: 0x58
	private static readonly Int32[] Log2Poly5Lut4Table; //Field offset: 0x60
	private static readonly Int32[] Log2Poly3Lut8Table; //Field offset: 0x68
	private static readonly Int32[] Log2Poly3Lut16Table; //Field offset: 0x70
	private static readonly Int32[] Log2Poly4Lut16Table; //Field offset: 0x78
	private static readonly Int32[] AtanPoly5Lut8Table; //Field offset: 0x80
	private static readonly Int32[] AtanPoly3Lut8Table; //Field offset: 0x88

	private static FixedUtil() { }

	public static int AtanPoly3Lut8(int a) { }

	public static int AtanPoly4(int a) { }

	public static int AtanPoly5Lut8(int a) { }

	public static int Exp2Poly3(int a) { }

	public static int Exp2Poly4(int a) { }

	public static int Exp2Poly5(int a) { }

	public static void InvalidArgument(string funcName, string argName, int argValue) { }

	public static void InvalidArgument(string funcName, string argNames, int argValue1, int argValue2) { }

	public static void InvalidArgument(string funcName, string argName, long argValue) { }

	public static void InvalidArgument(string funcName, string argNames, long argValue1, long argValue2) { }

	public static int Log2Poly3Lut16(int a) { }

	public static int Log2Poly3Lut8(int a) { }

	public static int Log2Poly4Lut16(int a) { }

	public static int Log2Poly4Lut4(int a) { }

	public static int Log2Poly5(int a) { }

	public static int Log2Poly5Lut4(int a) { }

	public static long LogicalShiftRight(long v, int shift) { }

	public static int LogPoly3Lut4(int a) { }

	public static int LogPoly3Lut8(int a) { }

	public static int LogPoly5(int a) { }

	public static int LogPoly5Lut8(int a) { }

	public static int Qmul29(int a, int b) { }

	public static int Qmul30(int a, int b) { }

	public static int RcpPoly3Lut4(int a) { }

	public static int RcpPoly4(int a) { }

	public static int RcpPoly4Lut8(int a) { }

	public static int RcpPoly6(int a) { }

	public static int RSqrtPoly3(int a) { }

	public static int RSqrtPoly3Lut16(int a) { }

	public static int RSqrtPoly5(int a) { }

	public static void SetInvalidArgumentHandler(Action<String, String, Int32> handler32, Action<String, String, Int32, Int32> handler32_32, Action<String, String, Int64> handler64, Action<String, String, Int64, Int64> handler64_64) { }

	public static void SetThrowOnInvalidArgument() { }

	public static int ShiftLeft(int v, int shift) { }

	public static long ShiftRight(long v, int shift) { }

	public static int ShiftRight(int v, int shift) { }

	public static int SinPoly2(int a) { }

	public static int SinPoly3(int a) { }

	public static int SinPoly4(int a) { }

	public static int SqrtPoly3(int a) { }

	public static int SqrtPoly3Lut8(int a) { }

	public static int SqrtPoly4(int a) { }

}

