namespace FixMath;

public struct F32Vec3 : IEquatable<F32Vec3>
{
	public int RawX; //Field offset: 0x0
	public int RawY; //Field offset: 0x4
	public int RawZ; //Field offset: 0x8

	public static F32Vec3 AxisX
	{
		 get { } //Length: 16
	}

	public static F32Vec3 AxisY
	{
		 get { } //Length: 16
	}

	public static F32Vec3 AxisZ
	{
		 get { } //Length: 16
	}

	public static F32Vec3 Back
	{
		 get { } //Length: 16
	}

	public static F32Vec3 Down
	{
		 get { } //Length: 18
	}

	public static F32Vec3 Forward
	{
		 get { } //Length: 16
	}

	public static F32Vec3 Left
	{
		 get { } //Length: 16
	}

	public static F32Vec3 One
	{
		 get { } //Length: 24
	}

	public static F32Vec3 Right
	{
		 get { } //Length: 16
	}

	public static F32Vec3 Up
	{
		 get { } //Length: 16
	}

	public F32 X
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public F32 Y
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public F32 Z
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public static F32Vec3 Zero
	{
		 get { } //Length: 12
	}

	private F32Vec3(int x, int y, int z) { }

	public F32Vec3(F32 x, F32 y, F32 z) { }

	public static F32Vec3 Clamp(F32Vec3 a, F32 min, F32 max) { }

	public static F32Vec3 Clamp(F32Vec3 a, F32Vec3 min, F32Vec3 max) { }

	public static F32Vec3 Cos(F32Vec3 a) { }

	public static F32Vec3 CosFast(F32Vec3 a) { }

	public static F32Vec3 CosFastest(F32Vec3 a) { }

	public static F32Vec3 Cross(F32Vec3 a, F32Vec3 b) { }

	public static F32 Distance(F32Vec3 a, F32Vec3 b) { }

	public static F32 DistanceFast(F32Vec3 a, F32Vec3 b) { }

	public static F32 DistanceFastest(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 Div(F32Vec3 a, F32 b) { }

	public static F32Vec3 Div(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 DivFast(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 DivFast(F32Vec3 a, F32 b) { }

	public static F32Vec3 DivFastest(F32Vec3 a, F32 b) { }

	public static F32Vec3 DivFastest(F32Vec3 a, F32Vec3 b) { }

	public static F32 Dot(F32Vec3 a, F32Vec3 b) { }

	public override bool Equals(F32Vec3 other) { }

	public virtual bool Equals(object obj) { }

	public static F32Vec3 Exp(F32Vec3 a) { }

	public static F32Vec3 Exp2(F32Vec3 a) { }

	public static F32Vec3 Exp2Fast(F32Vec3 a) { }

	public static F32Vec3 Exp2Fastest(F32Vec3 a) { }

	public static F32Vec3 ExpFast(F32Vec3 a) { }

	public static F32Vec3 ExpFastest(F32Vec3 a) { }

	public static F32Vec3 FromDouble(double x, double y, double z) { }

	public static F32Vec3 FromFloat(float x, float y, float z) { }

	public static F32Vec3 FromInt(int x, int y, int z) { }

	public static F32Vec3 get_AxisX() { }

	public static F32Vec3 get_AxisY() { }

	public static F32Vec3 get_AxisZ() { }

	public static F32Vec3 get_Back() { }

	public static F32Vec3 get_Down() { }

	public static F32Vec3 get_Forward() { }

	public static F32Vec3 get_Left() { }

	public static F32Vec3 get_One() { }

	public static F32Vec3 get_Right() { }

	public static F32Vec3 get_Up() { }

	public F32 get_X() { }

	public F32 get_Y() { }

	public F32 get_Z() { }

	public static F32Vec3 get_Zero() { }

	public virtual int GetHashCode() { }

	public static F32 Length(F32Vec3 a) { }

	public static F32 LengthFast(F32Vec3 a) { }

	public static F32 LengthFastest(F32Vec3 a) { }

	public static F32 LengthSqr(F32Vec3 a) { }

	public static F32Vec3 Lerp(F32Vec3 a, F32Vec3 b, F32 t) { }

	public static F32Vec3 Log(F32Vec3 a) { }

	public static F32Vec3 Log2(F32Vec3 a) { }

	public static F32Vec3 Log2Fast(F32Vec3 a) { }

	public static F32Vec3 Log2Fastest(F32Vec3 a) { }

	public static F32Vec3 LogFast(F32Vec3 a) { }

	public static F32Vec3 LogFastest(F32Vec3 a) { }

	public static F32Vec3 Max(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 Min(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 Normalize(F32Vec3 a) { }

	public static F32Vec3 NormalizeFast(F32Vec3 a) { }

	public static F32Vec3 NormalizeFastest(F32Vec3 a) { }

	public static F32Vec3 op_Addition(F32Vec3 a, F32 b) { }

	public static F32Vec3 op_Addition(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 op_Addition(F32 a, F32Vec3 b) { }

	public static F32Vec3 op_Division(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 op_Division(F32Vec3 a, F32 b) { }

	public static F32Vec3 op_Division(F32 a, F32Vec3 b) { }

	public static bool op_Equality(F32Vec3 a, F32Vec3 b) { }

	public static bool op_Inequality(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 op_Modulus(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 op_Modulus(F32Vec3 a, F32 b) { }

	public static F32Vec3 op_Modulus(F32 a, F32Vec3 b) { }

	public static F32Vec3 op_Multiply(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 op_Multiply(F32 a, F32Vec3 b) { }

	public static F32Vec3 op_Multiply(F32Vec3 a, F32 b) { }

	public static F32Vec3 op_Subtraction(F32 a, F32Vec3 b) { }

	public static F32Vec3 op_Subtraction(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 op_Subtraction(F32Vec3 a, F32 b) { }

	public static F32Vec3 op_UnaryNegation(F32Vec3 a) { }

	public static F32Vec3 Pow(F32Vec3 a, F32 b) { }

	public static F32Vec3 Pow(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 Pow(F32 a, F32Vec3 b) { }

	public static F32Vec3 PowFast(F32Vec3 a, F32 b) { }

	public static F32Vec3 PowFast(F32 a, F32Vec3 b) { }

	public static F32Vec3 PowFast(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 PowFastest(F32Vec3 a, F32 b) { }

	public static F32Vec3 PowFastest(F32 a, F32Vec3 b) { }

	public static F32Vec3 PowFastest(F32Vec3 a, F32Vec3 b) { }

	public static F32Vec3 Rcp(F32Vec3 a) { }

	public static F32Vec3 RcpFast(F32Vec3 a) { }

	public static F32Vec3 RcpFastest(F32Vec3 a) { }

	public static F32Vec3 RSqrt(F32Vec3 a) { }

	public static F32Vec3 RSqrtFast(F32Vec3 a) { }

	public static F32Vec3 RSqrtFastest(F32Vec3 a) { }

	public void set_X(F32 value) { }

	public void set_Y(F32 value) { }

	public void set_Z(F32 value) { }

	public static F32Vec3 Sin(F32Vec3 a) { }

	public static F32Vec3 SinFast(F32Vec3 a) { }

	public static F32Vec3 SinFastest(F32Vec3 a) { }

	public static F32Vec3 Sqrt(F32Vec3 a) { }

	public static F32Vec3 SqrtFast(F32Vec3 a) { }

	public static F32Vec3 SqrtFastest(F32Vec3 a) { }

	public static F32Vec3 SqrtPrecise(F32Vec3 a) { }

	public virtual string ToString() { }

}

