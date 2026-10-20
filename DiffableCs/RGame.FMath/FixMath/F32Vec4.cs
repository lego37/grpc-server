namespace FixMath;

public struct F32Vec4 : IEquatable<F32Vec4>
{
	public int RawX; //Field offset: 0x0
	public int RawY; //Field offset: 0x4
	public int RawZ; //Field offset: 0x8
	public int RawW; //Field offset: 0xC

	public static F32Vec4 AxisW
	{
		 get { } //Length: 19
	}

	public static F32Vec4 AxisX
	{
		 get { } //Length: 17
	}

	public static F32Vec4 AxisY
	{
		 get { } //Length: 19
	}

	public static F32Vec4 AxisZ
	{
		 get { } //Length: 17
	}

	public static F32Vec4 One
	{
		 get { } //Length: 31
	}

	public F32 W
	{
		 get { } //Length: 4
		 set { } //Length: 4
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

	public static F32Vec4 Zero
	{
		 get { } //Length: 13
	}

	private F32Vec4(int x, int y, int z, int w) { }

	public F32Vec4(F32 x, F32 y, F32 z, F32 w) { }

	public static F32Vec4 Clamp(F32Vec4 a, F32 min, F32 max) { }

	public static F32Vec4 Clamp(F32Vec4 a, F32Vec4 min, F32Vec4 max) { }

	public static F32Vec4 Cos(F32Vec4 a) { }

	public static F32Vec4 CosFast(F32Vec4 a) { }

	public static F32Vec4 CosFastest(F32Vec4 a) { }

	public static F32 Distance(F32Vec4 a, F32Vec4 b) { }

	public static F32 DistanceFast(F32Vec4 a, F32Vec4 b) { }

	public static F32 DistanceFastest(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 Div(F32Vec4 a, F32 b) { }

	public static F32Vec4 Div(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 DivFast(F32Vec4 a, F32 b) { }

	public static F32Vec4 DivFast(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 DivFastest(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 DivFastest(F32Vec4 a, F32 b) { }

	public static F32 Dot(F32Vec4 a, F32Vec4 b) { }

	public override bool Equals(F32Vec4 other) { }

	public virtual bool Equals(object obj) { }

	public static F32Vec4 Exp(F32Vec4 a) { }

	public static F32Vec4 Exp2(F32Vec4 a) { }

	public static F32Vec4 Exp2Fast(F32Vec4 a) { }

	public static F32Vec4 Exp2Fastest(F32Vec4 a) { }

	public static F32Vec4 ExpFast(F32Vec4 a) { }

	public static F32Vec4 ExpFastest(F32Vec4 a) { }

	public static F32Vec4 FromDouble(double x, double y, double z, double w) { }

	public static F32Vec4 FromFloat(float x, float y, float z, float w) { }

	public static F32Vec4 FromInt(int x, int y, int z, int w) { }

	public static F32Vec4 get_AxisW() { }

	public static F32Vec4 get_AxisX() { }

	public static F32Vec4 get_AxisY() { }

	public static F32Vec4 get_AxisZ() { }

	public static F32Vec4 get_One() { }

	public F32 get_W() { }

	public F32 get_X() { }

	public F32 get_Y() { }

	public F32 get_Z() { }

	public static F32Vec4 get_Zero() { }

	public virtual int GetHashCode() { }

	public static F32 Length(F32Vec4 a) { }

	public static F32 LengthFast(F32Vec4 a) { }

	public static F32 LengthFastest(F32Vec4 a) { }

	public static F32 LengthSqr(F32Vec4 a) { }

	public static F32Vec4 Lerp(F32Vec4 a, F32Vec4 b, F32 t) { }

	public static F32Vec4 Log(F32Vec4 a) { }

	public static F32Vec4 Log2(F32Vec4 a) { }

	public static F32Vec4 Log2Fast(F32Vec4 a) { }

	public static F32Vec4 Log2Fastest(F32Vec4 a) { }

	public static F32Vec4 LogFast(F32Vec4 a) { }

	public static F32Vec4 LogFastest(F32Vec4 a) { }

	public static F32Vec4 Max(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 Min(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 Normalize(F32Vec4 a) { }

	public static F32Vec4 NormalizeFast(F32Vec4 a) { }

	public static F32Vec4 NormalizeFastest(F32Vec4 a) { }

	public static F32Vec4 op_Addition(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 op_Addition(F32 a, F32Vec4 b) { }

	public static F32Vec4 op_Addition(F32Vec4 a, F32 b) { }

	public static F32Vec4 op_Division(F32Vec4 a, F32 b) { }

	public static F32Vec4 op_Division(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 op_Division(F32 a, F32Vec4 b) { }

	public static bool op_Equality(F32Vec4 a, F32Vec4 b) { }

	public static bool op_Inequality(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 op_Modulus(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 op_Modulus(F32Vec4 a, F32 b) { }

	public static F32Vec4 op_Modulus(F32 a, F32Vec4 b) { }

	public static F32Vec4 op_Multiply(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 op_Multiply(F32 a, F32Vec4 b) { }

	public static F32Vec4 op_Multiply(F32Vec4 a, F32 b) { }

	public static F32Vec4 op_Subtraction(F32Vec4 a, F32 b) { }

	public static F32Vec4 op_Subtraction(F32 a, F32Vec4 b) { }

	public static F32Vec4 op_Subtraction(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 op_UnaryNegation(F32Vec4 a) { }

	public static F32Vec4 Pow(F32Vec4 a, F32 b) { }

	public static F32Vec4 Pow(F32 a, F32Vec4 b) { }

	public static F32Vec4 Pow(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 PowFast(F32 a, F32Vec4 b) { }

	public static F32Vec4 PowFast(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 PowFast(F32Vec4 a, F32 b) { }

	public static F32Vec4 PowFastest(F32Vec4 a, F32 b) { }

	public static F32Vec4 PowFastest(F32 a, F32Vec4 b) { }

	public static F32Vec4 PowFastest(F32Vec4 a, F32Vec4 b) { }

	public static F32Vec4 Rcp(F32Vec4 a) { }

	public static F32Vec4 RcpFast(F32Vec4 a) { }

	public static F32Vec4 RcpFastest(F32Vec4 a) { }

	public static F32Vec4 RSqrt(F32Vec4 a) { }

	public static F32Vec4 RSqrtFast(F32Vec4 a) { }

	public static F32Vec4 RSqrtFastest(F32Vec4 a) { }

	public void set_W(F32 value) { }

	public void set_X(F32 value) { }

	public void set_Y(F32 value) { }

	public void set_Z(F32 value) { }

	public static F32Vec4 Sin(F32Vec4 a) { }

	public static F32Vec4 SinFast(F32Vec4 a) { }

	public static F32Vec4 SinFastest(F32Vec4 a) { }

	public static F32Vec4 Sqrt(F32Vec4 a) { }

	public static F32Vec4 SqrtFast(F32Vec4 a) { }

	public static F32Vec4 SqrtFastest(F32Vec4 a) { }

	public static F32Vec4 SqrtPrecise(F32Vec4 a) { }

	public virtual string ToString() { }

}

