namespace FixMath;

public struct F64Vec3 : IEquatable<F64Vec3>
{
	public long RawX; //Field offset: 0x0
	public long RawY; //Field offset: 0x8
	public long RawZ; //Field offset: 0x10

	public static F64Vec3 AxisX
	{
		 get { } //Length: 27
	}

	public static F64Vec3 AxisY
	{
		 get { } //Length: 27
	}

	public static F64Vec3 AxisZ
	{
		 get { } //Length: 27
	}

	public static F64Vec3 Back
	{
		 get { } //Length: 27
	}

	public static F64Vec3 Down
	{
		 get { } //Length: 27
	}

	public static F64Vec3 Forward
	{
		 get { } //Length: 27
	}

	public static F64Vec3 Left
	{
		 get { } //Length: 27
	}

	public static F64Vec3 One
	{
		 get { } //Length: 25
	}

	public static F64Vec3 Right
	{
		 get { } //Length: 27
	}

	public static F64Vec3 Up
	{
		 get { } //Length: 27
	}

	public F64 X
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public F64 Y
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public F64 Z
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public static F64Vec3 Zero
	{
		 get { } //Length: 17
	}

	private F64Vec3(long x, long y, long z) { }

	public F64Vec3(F32Vec3 src) { }

	public F64Vec3(F64 x, F64 y, F64 z) { }

	public static F64Vec3 Clamp(F64Vec3 a, F64 min, F64 max) { }

	public static F64Vec3 Clamp(F64Vec3 a, F64Vec3 min, F64Vec3 max) { }

	public static F64Vec3 Cos(F64Vec3 a) { }

	public static F64Vec3 CosFast(F64Vec3 a) { }

	public static F64Vec3 CosFastest(F64Vec3 a) { }

	public static F64Vec3 Cross(F64Vec3 a, F64Vec3 b) { }

	public static F64 Distance(F64Vec3 a, F64Vec3 b) { }

	public static F64 DistanceFast(F64Vec3 a, F64Vec3 b) { }

	public static F64 DistanceFastest(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 Div(F64Vec3 a, F64 b) { }

	public static F64Vec3 Div(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 DivFast(F64Vec3 a, F64 b) { }

	public static F64Vec3 DivFast(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 DivFastest(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 DivFastest(F64Vec3 a, F64 b) { }

	public static F64 Dot(F64Vec3 a, F64Vec3 b) { }

	public override bool Equals(F64Vec3 other) { }

	public virtual bool Equals(object obj) { }

	public static F64Vec3 Exp(F64Vec3 a) { }

	public static F64Vec3 Exp2(F64Vec3 a) { }

	public static F64Vec3 Exp2Fast(F64Vec3 a) { }

	public static F64Vec3 Exp2Fastest(F64Vec3 a) { }

	public static F64Vec3 ExpFast(F64Vec3 a) { }

	public static F64Vec3 ExpFastest(F64Vec3 a) { }

	public static F64Vec3 FromDouble(double x, double y, double z) { }

	public static F64Vec3 FromFloat(float x, float y, float z) { }

	public static F64Vec3 FromInt(int x, int y, int z) { }

	public static F64Vec3 get_AxisX() { }

	public static F64Vec3 get_AxisY() { }

	public static F64Vec3 get_AxisZ() { }

	public static F64Vec3 get_Back() { }

	public static F64Vec3 get_Down() { }

	public static F64Vec3 get_Forward() { }

	public static F64Vec3 get_Left() { }

	public static F64Vec3 get_One() { }

	public static F64Vec3 get_Right() { }

	public static F64Vec3 get_Up() { }

	public F64 get_X() { }

	public F64 get_Y() { }

	public F64 get_Z() { }

	public static F64Vec3 get_Zero() { }

	public virtual int GetHashCode() { }

	public static F64 Length(F64Vec3 a) { }

	public static F64 LengthFast(F64Vec3 a) { }

	public static F64 LengthFastest(F64Vec3 a) { }

	public static F64 LengthSqr(F64Vec3 a) { }

	public static F64Vec3 Lerp(F64Vec3 a, F64Vec3 b, F64 t) { }

	public static F64Vec3 Log(F64Vec3 a) { }

	public static F64Vec3 Log2(F64Vec3 a) { }

	public static F64Vec3 Log2Fast(F64Vec3 a) { }

	public static F64Vec3 Log2Fastest(F64Vec3 a) { }

	public static F64Vec3 LogFast(F64Vec3 a) { }

	public static F64Vec3 LogFastest(F64Vec3 a) { }

	public static F64Vec3 Max(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 Min(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 Normalize(F64Vec3 a) { }

	public static F64Vec3 NormalizeFast(F64Vec3 a) { }

	public static F64Vec3 NormalizeFastest(F64Vec3 a) { }

	public static F64Vec3 op_Addition(F64Vec3 a, F64 b) { }

	public static F64Vec3 op_Addition(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 op_Addition(F64 a, F64Vec3 b) { }

	public static F64Vec3 op_Division(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 op_Division(F64Vec3 a, F64 b) { }

	public static F64Vec3 op_Division(F64 a, F64Vec3 b) { }

	public static bool op_Equality(F64Vec3 a, F64Vec3 b) { }

	public static bool op_Inequality(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 op_Modulus(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 op_Modulus(F64Vec3 a, F64 b) { }

	public static F64Vec3 op_Modulus(F64 a, F64Vec3 b) { }

	public static F64Vec3 op_Multiply(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 op_Multiply(F64 a, F64Vec3 b) { }

	public static F64Vec3 op_Multiply(F64Vec3 a, F64 b) { }

	public static F64Vec3 op_Subtraction(F64 a, F64Vec3 b) { }

	public static F64Vec3 op_Subtraction(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 op_Subtraction(F64Vec3 a, F64 b) { }

	public static F64Vec3 op_UnaryNegation(F64Vec3 a) { }

	public static F64Vec3 Pow(F64Vec3 a, F64 b) { }

	public static F64Vec3 Pow(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 Pow(F64 a, F64Vec3 b) { }

	public static F64Vec3 PowFast(F64Vec3 a, F64 b) { }

	public static F64Vec3 PowFast(F64 a, F64Vec3 b) { }

	public static F64Vec3 PowFast(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 PowFastest(F64Vec3 a, F64 b) { }

	public static F64Vec3 PowFastest(F64 a, F64Vec3 b) { }

	public static F64Vec3 PowFastest(F64Vec3 a, F64Vec3 b) { }

	public static F64Vec3 Rcp(F64Vec3 a) { }

	public static F64Vec3 RcpFast(F64Vec3 a) { }

	public static F64Vec3 RcpFastest(F64Vec3 a) { }

	public static F64Vec3 RSqrt(F64Vec3 a) { }

	public static F64Vec3 RSqrtFast(F64Vec3 a) { }

	public static F64Vec3 RSqrtFastest(F64Vec3 a) { }

	public void set_X(F64 value) { }

	public void set_Y(F64 value) { }

	public void set_Z(F64 value) { }

	public static F64Vec3 Sin(F64Vec3 a) { }

	public static F64Vec3 SinFast(F64Vec3 a) { }

	public static F64Vec3 SinFastest(F64Vec3 a) { }

	public static F64Vec3 Sqrt(F64Vec3 a) { }

	public static F64Vec3 SqrtFast(F64Vec3 a) { }

	public static F64Vec3 SqrtFastest(F64Vec3 a) { }

	public static F64Vec3 SqrtPrecise(F64Vec3 a) { }

	public virtual string ToString() { }

}

