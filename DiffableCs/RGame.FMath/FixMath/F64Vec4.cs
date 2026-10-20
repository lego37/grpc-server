namespace FixMath;

public struct F64Vec4 : IEquatable<F64Vec4>
{
	public long RawX; //Field offset: 0x0
	public long RawY; //Field offset: 0x8
	public long RawZ; //Field offset: 0x10
	public long RawW; //Field offset: 0x18

	public static F64Vec4 AxisW
	{
		 get { } //Length: 31
	}

	public static F64Vec4 AxisX
	{
		 get { } //Length: 31
	}

	public static F64Vec4 AxisY
	{
		 get { } //Length: 31
	}

	public static F64Vec4 AxisZ
	{
		 get { } //Length: 31
	}

	public static F64Vec4 One
	{
		 get { } //Length: 29
	}

	public F64 W
	{
		 get { } //Length: 5
		 set { } //Length: 5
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

	public static F64Vec4 Zero
	{
		 get { } //Length: 21
	}

	private F64Vec4(long x, long y, long z, long w) { }

	public F64Vec4(F64 x, F64 y, F64 z, F64 w) { }

	public static F64Vec4 Clamp(F64Vec4 a, F64 min, F64 max) { }

	public static F64Vec4 Clamp(F64Vec4 a, F64Vec4 min, F64Vec4 max) { }

	public static F64Vec4 Cos(F64Vec4 a) { }

	public static F64Vec4 CosFast(F64Vec4 a) { }

	public static F64Vec4 CosFastest(F64Vec4 a) { }

	public static F64 Distance(F64Vec4 a, F64Vec4 b) { }

	public static F64 DistanceFast(F64Vec4 a, F64Vec4 b) { }

	public static F64 DistanceFastest(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 Div(F64Vec4 a, F64 b) { }

	public static F64Vec4 Div(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 DivFast(F64Vec4 a, F64 b) { }

	public static F64Vec4 DivFast(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 DivFastest(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 DivFastest(F64Vec4 a, F64 b) { }

	public static F64 Dot(F64Vec4 a, F64Vec4 b) { }

	public override bool Equals(F64Vec4 other) { }

	public virtual bool Equals(object obj) { }

	public static F64Vec4 Exp(F64Vec4 a) { }

	public static F64Vec4 Exp2(F64Vec4 a) { }

	public static F64Vec4 Exp2Fast(F64Vec4 a) { }

	public static F64Vec4 Exp2Fastest(F64Vec4 a) { }

	public static F64Vec4 ExpFast(F64Vec4 a) { }

	public static F64Vec4 ExpFastest(F64Vec4 a) { }

	public static F64Vec4 FromDouble(double x, double y, double z, double w) { }

	public static F64Vec4 FromFloat(float x, float y, float z, float w) { }

	public static F64Vec4 FromInt(int x, int y, int z, int w) { }

	public static F64Vec4 get_AxisW() { }

	public static F64Vec4 get_AxisX() { }

	public static F64Vec4 get_AxisY() { }

	public static F64Vec4 get_AxisZ() { }

	public static F64Vec4 get_One() { }

	public F64 get_W() { }

	public F64 get_X() { }

	public F64 get_Y() { }

	public F64 get_Z() { }

	public static F64Vec4 get_Zero() { }

	public virtual int GetHashCode() { }

	public static F64 Length(F64Vec4 a) { }

	public static F64 LengthFast(F64Vec4 a) { }

	public static F64 LengthFastest(F64Vec4 a) { }

	public static F64 LengthSqr(F64Vec4 a) { }

	public static F64Vec4 Lerp(F64Vec4 a, F64Vec4 b, F64 t) { }

	public static F64Vec4 Log(F64Vec4 a) { }

	public static F64Vec4 Log2(F64Vec4 a) { }

	public static F64Vec4 Log2Fast(F64Vec4 a) { }

	public static F64Vec4 Log2Fastest(F64Vec4 a) { }

	public static F64Vec4 LogFast(F64Vec4 a) { }

	public static F64Vec4 LogFastest(F64Vec4 a) { }

	public static F64Vec4 Max(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 Min(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 Normalize(F64Vec4 a) { }

	public static F64Vec4 NormalizeFast(F64Vec4 a) { }

	public static F64Vec4 NormalizeFastest(F64Vec4 a) { }

	public static F64Vec4 op_Addition(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 op_Addition(F64 a, F64Vec4 b) { }

	public static F64Vec4 op_Addition(F64Vec4 a, F64 b) { }

	public static F64Vec4 op_Division(F64Vec4 a, F64 b) { }

	public static F64Vec4 op_Division(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 op_Division(F64 a, F64Vec4 b) { }

	public static bool op_Equality(F64Vec4 a, F64Vec4 b) { }

	public static bool op_Inequality(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 op_Modulus(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 op_Modulus(F64Vec4 a, F64 b) { }

	public static F64Vec4 op_Modulus(F64 a, F64Vec4 b) { }

	public static F64Vec4 op_Multiply(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 op_Multiply(F64 a, F64Vec4 b) { }

	public static F64Vec4 op_Multiply(F64Vec4 a, F64 b) { }

	public static F64Vec4 op_Subtraction(F64Vec4 a, F64 b) { }

	public static F64Vec4 op_Subtraction(F64 a, F64Vec4 b) { }

	public static F64Vec4 op_Subtraction(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 op_UnaryNegation(F64Vec4 a) { }

	public static F64Vec4 Pow(F64Vec4 a, F64 b) { }

	public static F64Vec4 Pow(F64 a, F64Vec4 b) { }

	public static F64Vec4 Pow(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 PowFast(F64 a, F64Vec4 b) { }

	public static F64Vec4 PowFast(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 PowFast(F64Vec4 a, F64 b) { }

	public static F64Vec4 PowFastest(F64Vec4 a, F64 b) { }

	public static F64Vec4 PowFastest(F64 a, F64Vec4 b) { }

	public static F64Vec4 PowFastest(F64Vec4 a, F64Vec4 b) { }

	public static F64Vec4 Rcp(F64Vec4 a) { }

	public static F64Vec4 RcpFast(F64Vec4 a) { }

	public static F64Vec4 RcpFastest(F64Vec4 a) { }

	public static F64Vec4 RSqrt(F64Vec4 a) { }

	public static F64Vec4 RSqrtFast(F64Vec4 a) { }

	public static F64Vec4 RSqrtFastest(F64Vec4 a) { }

	public void set_W(F64 value) { }

	public void set_X(F64 value) { }

	public void set_Y(F64 value) { }

	public void set_Z(F64 value) { }

	public static F64Vec4 Sin(F64Vec4 a) { }

	public static F64Vec4 SinFast(F64Vec4 a) { }

	public static F64Vec4 SinFastest(F64Vec4 a) { }

	public static F64Vec4 Sqrt(F64Vec4 a) { }

	public static F64Vec4 SqrtFast(F64Vec4 a) { }

	public static F64Vec4 SqrtFastest(F64Vec4 a) { }

	public static F64Vec4 SqrtPrecise(F64Vec4 a) { }

	public virtual string ToString() { }

}

