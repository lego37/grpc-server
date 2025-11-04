namespace MagicaCloth2;

public class DataUtility
{

	public DataUtility() { }

	public static float4x4 ConvertAnimationCurve(AnimationCurve curve) { }

	public static float EvaluateCurve(in float4x4 curve, float time) { }

	public static ColliderType GetColliderType(in ExBitFlag8 flag) { }

	public static uint Pack12_20(int hi, int low) { }

	public static ulong Pack32(in int4 a) { }

	public static uint Pack32(int x, int y, int z, int w) { }

	public static uint Pack32(int hi, int low) { }

	public static uint Pack32Sort(int a, int b) { }

	public static ulong Pack64(in int4 a) { }

	public static ulong Pack64(int x, int y, int z, int w) { }

	public static int2 PackInt2(int d0, int d1) { }

	public static int2 PackInt2(in int2 d) { }

	public static int3 PackInt3(int d0, int d1, int d2) { }

	public static int3 PackInt3(in int3 d) { }

	public static int4 PackInt4(int d0, int d1, int d2, int d3) { }

	public static int4 PackInt4(int4 d) { }

	public static int RemainingData(in int3 data, in int2 use) { }

	public static ExBitFlag8 SetColliderType(ExBitFlag8 flag, ColliderType ctype) { }

	public static void Unpack12_20(uint pack, out int hi, out int low) { }

	public static int Unpack12_20Hi(uint pack) { }

	public static int Unpack12_20Low(uint pack) { }

	public static int4 Unpack32(in uint pack) { }

	public static int Unpack32Hi(uint pack) { }

	public static int Unpack32Low(uint pack) { }

	public static int4 Unpack64(in ulong pack) { }

	public static int Unpack64W(in ulong pack) { }

	public static int Unpack64X(in ulong pack) { }

	public static int Unpack64Y(in ulong pack) { }

	public static int Unpack64Z(in ulong pack) { }

}

