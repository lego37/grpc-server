namespace FixMath;

public struct F32Vec2 : IEquatable<F32Vec2>
{
	public int RawX; //Field offset: 0x0
	public int RawY; //Field offset: 0x4

	public static F32Vec2 AxisX
	{
		 get { } //Length: 15
	}

	public static F32Vec2 AxisY
	{
		 get { } //Length: 22
	}

	public static F32Vec2 Down
	{
		 get { } //Length: 22
	}

	public static F32Vec2 Left
	{
		 get { } //Length: 22
	}

	public static F32Vec2 One
	{
		 get { } //Length: 22
	}

	public static F32Vec2 Right
	{
		 get { } //Length: 15
	}

	public static F32Vec2 Up
	{
		 get { } //Length: 22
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

	public static F32Vec2 Zero
	{
		 get { } //Length: 8
	}

	public F32Vec2(F32 x, F32 y) { }

	private F32Vec2(int x, int y) { }

	public static F32Vec2 Clamp(F32Vec2 a, F32 min, F32 max) { }

	public static F32Vec2 Clamp(F32Vec2 a, F32Vec2 min, F32Vec2 max) { }

	public static F32Vec2 Cos(F32Vec2 a) { }

	public static F32Vec2 CosFast(F32Vec2 a) { }

	public static F32Vec2 CosFastest(F32Vec2 a) { }

	public static F32 Distance(F32Vec2 a, F32Vec2 b) { }

	public static F32 DistanceFast(F32Vec2 a, F32Vec2 b) { }

	public static F32 DistanceFastest(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 Div(F32Vec2 a, F32 b) { }

	public static F32Vec2 Div(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 DivFast(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 DivFast(F32Vec2 a, F32 b) { }

	public static F32Vec2 DivFastest(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 DivFastest(F32Vec2 a, F32 b) { }

	public static F32 Dot(F32Vec2 a, F32Vec2 b) { }

	public override bool Equals(F32Vec2 other) { }

	public virtual bool Equals(object obj) { }

	public static F32Vec2 Exp(F32Vec2 a) { }

	public static F32Vec2 Exp2(F32Vec2 a) { }

	public static F32Vec2 Exp2Fast(F32Vec2 a) { }

	public static F32Vec2 Exp2Fastest(F32Vec2 a) { }

	public static F32Vec2 ExpFast(F32Vec2 a) { }

	public static F32Vec2 ExpFastest(F32Vec2 a) { }

	public static F32Vec2 FromDouble(double x, double y) { }

	public static F32Vec2 FromFloat(float x, float y) { }

	public static F32Vec2 FromInt(int x, int y) { }

	public static F32Vec2 get_AxisX() { }

	public static F32Vec2 get_AxisY() { }

	public static F32Vec2 get_Down() { }

	public static F32Vec2 get_Left() { }

	public static F32Vec2 get_One() { }

	public static F32Vec2 get_Right() { }

	public static F32Vec2 get_Up() { }

	public F32 get_X() { }

	public F32 get_Y() { }

	public static F32Vec2 get_Zero() { }

	public virtual int GetHashCode() { }

	public static F32 Length(F32Vec2 a) { }

	public static F32 LengthFast(F32Vec2 a) { }

	public static F32 LengthFastest(F32Vec2 a) { }

	public static F32 LengthSqr(F32Vec2 a) { }

	public static F32Vec2 Lerp(F32Vec2 a, F32Vec2 b, F32 t) { }

	public static F32Vec2 Log(F32Vec2 a) { }

	public static F32Vec2 Log2(F32Vec2 a) { }

	public static F32Vec2 Log2Fast(F32Vec2 a) { }

	public static F32Vec2 Log2Fastest(F32Vec2 a) { }

	public static F32Vec2 LogFast(F32Vec2 a) { }

	public static F32Vec2 LogFastest(F32Vec2 a) { }

	public static F32Vec2 Max(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 Min(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 Normalize(F32Vec2 a) { }

	public static F32Vec2 NormalizeFast(F32Vec2 a) { }

	public static F32Vec2 NormalizeFastest(F32Vec2 a) { }

	public static F32Vec2 op_Addition(F32Vec2 a, F32 b) { }

	public static F32Vec2 op_Addition(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 op_Addition(F32 a, F32Vec2 b) { }

	public static F32Vec2 op_Division(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 op_Division(F32Vec2 a, F32 b) { }

	public static F32Vec2 op_Division(F32 a, F32Vec2 b) { }

	public static bool op_Equality(F32Vec2 a, F32Vec2 b) { }

	public static bool op_Inequality(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 op_Modulus(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 op_Modulus(F32Vec2 a, F32 b) { }

	public static F32Vec2 op_Modulus(F32 a, F32Vec2 b) { }

	public static F32Vec2 op_Multiply(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 op_Multiply(F32 a, F32Vec2 b) { }

	public static F32Vec2 op_Multiply(F32Vec2 a, F32 b) { }

	public static F32Vec2 op_Subtraction(F32 a, F32Vec2 b) { }

	public static F32Vec2 op_Subtraction(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 op_Subtraction(F32Vec2 a, F32 b) { }

	public static F32Vec2 op_UnaryNegation(F32Vec2 a) { }

	public static F32Vec2 Pow(F32Vec2 a, F32 b) { }

	public static F32Vec2 Pow(F32 a, F32Vec2 b) { }

	public static F32Vec2 Pow(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 PowFast(F32Vec2 a, F32 b) { }

	public static F32Vec2 PowFast(F32 a, F32Vec2 b) { }

	public static F32Vec2 PowFast(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 PowFastest(F32 a, F32Vec2 b) { }

	public static F32Vec2 PowFastest(F32Vec2 a, F32Vec2 b) { }

	public static F32Vec2 PowFastest(F32Vec2 a, F32 b) { }

	public static F32Vec2 Rcp(F32Vec2 a) { }

	public static F32Vec2 RcpFast(F32Vec2 a) { }

	public static F32Vec2 RcpFastest(F32Vec2 a) { }

	public static F32Vec2 RSqrt(F32Vec2 a) { }

	public static F32Vec2 RSqrtFast(F32Vec2 a) { }

	public static F32Vec2 RSqrtFastest(F32Vec2 a) { }

	public void set_X(F32 value) { }

	public void set_Y(F32 value) { }

	public static F32Vec2 Sin(F32Vec2 a) { }

	public static F32Vec2 SinFast(F32Vec2 a) { }

	public static F32Vec2 SinFastest(F32Vec2 a) { }

	public static F32Vec2 Sqrt(F32Vec2 a) { }

	public static F32Vec2 SqrtFast(F32Vec2 a) { }

	public static F32Vec2 SqrtFastest(F32Vec2 a) { }

	public static F32Vec2 SqrtPrecise(F32Vec2 a) { }

	public virtual string ToString() { }

}

