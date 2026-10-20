namespace FixMath;

public struct F64Vec2 : IEquatable<F64Vec2>
{
	public long RawX; //Field offset: 0x0
	public long RawY; //Field offset: 0x8

	public static F64Vec2 AxisX
	{
		 get { } //Length: 25
	}

	public static F64Vec2 AxisY
	{
		 get { } //Length: 25
	}

	public static F64Vec2 Down
	{
		 get { } //Length: 25
	}

	public static F64Vec2 Left
	{
		 get { } //Length: 25
	}

	public static F64Vec2 One
	{
		 get { } //Length: 21
	}

	public static F64Vec2 Right
	{
		 get { } //Length: 25
	}

	public static F64Vec2 Up
	{
		 get { } //Length: 25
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

	public static F64Vec2 Zero
	{
		 get { } //Length: 13
	}

	public F64Vec2(F64 x, F64 y) { }

	private F64Vec2(long x, long y) { }

	public static F64Vec2 Clamp(F64Vec2 a, F64 min, F64 max) { }

	public static F64Vec2 Clamp(F64Vec2 a, F64Vec2 min, F64Vec2 max) { }

	public static F64Vec2 Cos(F64Vec2 a) { }

	public static F64Vec2 CosFast(F64Vec2 a) { }

	public static F64Vec2 CosFastest(F64Vec2 a) { }

	public static F64 Distance(F64Vec2 a, F64Vec2 b) { }

	public static F64 DistanceFast(F64Vec2 a, F64Vec2 b) { }

	public static F64 DistanceFastest(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 Div(F64Vec2 a, F64 b) { }

	public static F64Vec2 Div(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 DivFast(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 DivFast(F64Vec2 a, F64 b) { }

	public static F64Vec2 DivFastest(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 DivFastest(F64Vec2 a, F64 b) { }

	public static F64 Dot(F64Vec2 a, F64Vec2 b) { }

	public override bool Equals(F64Vec2 other) { }

	public virtual bool Equals(object obj) { }

	public static F64Vec2 Exp(F64Vec2 a) { }

	public static F64Vec2 Exp2(F64Vec2 a) { }

	public static F64Vec2 Exp2Fast(F64Vec2 a) { }

	public static F64Vec2 Exp2Fastest(F64Vec2 a) { }

	public static F64Vec2 ExpFast(F64Vec2 a) { }

	public static F64Vec2 ExpFastest(F64Vec2 a) { }

	public static F64Vec2 FromDouble(double x, double y) { }

	public static F64Vec2 FromFloat(float x, float y) { }

	public static F64Vec2 FromInt(int x, int y) { }

	public static F64Vec2 get_AxisX() { }

	public static F64Vec2 get_AxisY() { }

	public static F64Vec2 get_Down() { }

	public static F64Vec2 get_Left() { }

	public static F64Vec2 get_One() { }

	public static F64Vec2 get_Right() { }

	public static F64Vec2 get_Up() { }

	public F64 get_X() { }

	public F64 get_Y() { }

	public static F64Vec2 get_Zero() { }

	public virtual int GetHashCode() { }

	public static F64 Length(F64Vec2 a) { }

	public static F64 LengthFast(F64Vec2 a) { }

	public static F64 LengthFastest(F64Vec2 a) { }

	public static F64 LengthSqr(F64Vec2 a) { }

	public static F64Vec2 Lerp(F64Vec2 a, F64Vec2 b, F64 t) { }

	public static F64Vec2 Log(F64Vec2 a) { }

	public static F64Vec2 Log2(F64Vec2 a) { }

	public static F64Vec2 Log2Fast(F64Vec2 a) { }

	public static F64Vec2 Log2Fastest(F64Vec2 a) { }

	public static F64Vec2 LogFast(F64Vec2 a) { }

	public static F64Vec2 LogFastest(F64Vec2 a) { }

	public static F64Vec2 Max(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 Min(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 Normalize(F64Vec2 a) { }

	public static F64Vec2 NormalizeFast(F64Vec2 a) { }

	public static F64Vec2 NormalizeFastest(F64Vec2 a) { }

	public static F64Vec2 op_Addition(F64Vec2 a, F64 b) { }

	public static F64Vec2 op_Addition(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 op_Addition(F64 a, F64Vec2 b) { }

	public static F64Vec2 op_Division(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 op_Division(F64Vec2 a, F64 b) { }

	public static F64Vec2 op_Division(F64 a, F64Vec2 b) { }

	public static bool op_Equality(F64Vec2 a, F64Vec2 b) { }

	public static bool op_Inequality(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 op_Modulus(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 op_Modulus(F64Vec2 a, F64 b) { }

	public static F64Vec2 op_Modulus(F64 a, F64Vec2 b) { }

	public static F64Vec2 op_Multiply(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 op_Multiply(F64 a, F64Vec2 b) { }

	public static F64Vec2 op_Multiply(F64Vec2 a, F64 b) { }

	public static F64Vec2 op_Subtraction(F64 a, F64Vec2 b) { }

	public static F64Vec2 op_Subtraction(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 op_Subtraction(F64Vec2 a, F64 b) { }

	public static F64Vec2 op_UnaryNegation(F64Vec2 a) { }

	public static F64Vec2 Pow(F64Vec2 a, F64 b) { }

	public static F64Vec2 Pow(F64 a, F64Vec2 b) { }

	public static F64Vec2 Pow(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 PowFast(F64Vec2 a, F64 b) { }

	public static F64Vec2 PowFast(F64 a, F64Vec2 b) { }

	public static F64Vec2 PowFast(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 PowFastest(F64 a, F64Vec2 b) { }

	public static F64Vec2 PowFastest(F64Vec2 a, F64Vec2 b) { }

	public static F64Vec2 PowFastest(F64Vec2 a, F64 b) { }

	public static F64Vec2 Rcp(F64Vec2 a) { }

	public static F64Vec2 RcpFast(F64Vec2 a) { }

	public static F64Vec2 RcpFastest(F64Vec2 a) { }

	public static F64Vec2 RSqrt(F64Vec2 a) { }

	public static F64Vec2 RSqrtFast(F64Vec2 a) { }

	public static F64Vec2 RSqrtFastest(F64Vec2 a) { }

	public void set_X(F64 value) { }

	public void set_Y(F64 value) { }

	public static F64Vec2 Sin(F64Vec2 a) { }

	public static F64Vec2 SinFast(F64Vec2 a) { }

	public static F64Vec2 SinFastest(F64Vec2 a) { }

	public static F64Vec2 Sqrt(F64Vec2 a) { }

	public static F64Vec2 SqrtFast(F64Vec2 a) { }

	public static F64Vec2 SqrtFastest(F64Vec2 a) { }

	public static F64Vec2 SqrtPrecise(F64Vec2 a) { }

	public virtual string ToString() { }

}

