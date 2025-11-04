namespace FixMath;

public struct F64 : IComparable<F64>, IEquatable<F64>
{
	public long Raw; //Field offset: 0x0

	public double Double
	{
		 get { } //Length: 17
	}

	public static F64 E
	{
		 get { } //Length: 11
	}

	public F32 F32
	{
		 get { } //Length: 8
	}

	public float Float
	{
		 get { } //Length: 17
	}

	public static F64 Half
	{
		 get { } //Length: 6
	}

	public static F64 MaxValue
	{
		 get { } //Length: 11
	}

	public static F64 MinValue
	{
		 get { } //Length: 11
	}

	public static F64 Neg1
	{
		 get { } //Length: 11
	}

	public static F64 One
	{
		 get { } //Length: 11
	}

	public static F64 Pi
	{
		 get { } //Length: 11
	}

	public static F64 Pi2
	{
		 get { } //Length: 11
	}

	public static F64 PiHalf
	{
		 get { } //Length: 11
	}

	public static F64 Two
	{
		 get { } //Length: 11
	}

	public static F64 Zero
	{
		 get { } //Length: 3
	}

	public F64(int v) { }

	public F64(F32 v) { }

	public F64(float v) { }

	public F64(double v) { }

	public static F64 Abs(F64 a) { }

	public static F64 Acos(F64 a) { }

	public static F64 AcosFast(F64 a) { }

	public static F64 AcosFastest(F64 a) { }

	public static F64 Asin(F64 a) { }

	public static F64 AsinFast(F64 a) { }

	public static F64 AsinFastest(F64 a) { }

	public static F64 Atan(F64 a) { }

	public static F64 Atan2(F64 y, F64 x) { }

	public static F64 Atan2Fast(F64 y, F64 x) { }

	public static F64 Atan2Fastest(F64 y, F64 x) { }

	public static F64 AtanFast(F64 a) { }

	public static F64 AtanFastest(F64 a) { }

	public static F64 Ceil(F64 a) { }

	public static int CeilToInt(F64 a) { }

	public static F64 Clamp(F64 a, F64 min, F64 max) { }

	public override int CompareTo(F64 other) { }

	public static F64 Cos(F64 a) { }

	public static F64 CosFast(F64 a) { }

	public static F64 CosFastest(F64 a) { }

	public static F64 DegToRad(F64 a) { }

	public static F64 Div(F64 a, F64 b) { }

	public static F64 Div2(F64 a) { }

	public static F64 DivFast(F64 a, F64 b) { }

	public static F64 DivFastest(F64 a, F64 b) { }

	public override bool Equals(F64 other) { }

	public virtual bool Equals(object obj) { }

	public static F64 Exp(F64 a) { }

	public static F64 Exp2(F64 a) { }

	public static F64 Exp2Fast(F64 a) { }

	public static F64 Exp2Fastest(F64 a) { }

	public static F64 ExpFast(F64 a) { }

	public static F64 ExpFastest(F64 a) { }

	public static F64 Fract(F64 a) { }

	public static F64 FromDouble(double v) { }

	public static F64 FromF32(F32 v) { }

	public static F64 FromFloat(float v) { }

	public static F64 FromInt(int v) { }

	public static F64 FromRaw(long raw) { }

	public double get_Double() { }

	public static F64 get_E() { }

	public F32 get_F32() { }

	public float get_Float() { }

	public static F64 get_Half() { }

	public static F64 get_MaxValue() { }

	public static F64 get_MinValue() { }

	public static F64 get_Neg1() { }

	public static F64 get_One() { }

	public static F64 get_Pi() { }

	public static F64 get_Pi2() { }

	public static F64 get_PiHalf() { }

	public static F64 get_Two() { }

	public static F64 get_Zero() { }

	public virtual int GetHashCode() { }

	public static F64 Lerp(F64 a, F64 b, F64 t) { }

	public static F64 Log(F64 a) { }

	public static F64 Log2(F64 a) { }

	public static F64 Log2Fast(F64 a) { }

	public static F64 Log2Fastest(F64 a) { }

	public static F64 LogFast(F64 a) { }

	public static F64 LogFastest(F64 a) { }

	public static F64 Max(F64 a, F64 b) { }

	public static F64 Min(F64 a, F64 b) { }

	public static F64 Nabs(F64 a) { }

	public static F64 op_Addition(int v1, F64 v2) { }

	public static F64 op_Addition(F64 v1, F64 v2) { }

	public static F64 op_Addition(F64 v1, int v2) { }

	public static F64 op_Decrement(F64 v1) { }

	public static F64 op_Division(F64 v1, int v2) { }

	public static F64 op_Division(F64 v1, F64 v2) { }

	public static F64 op_Division(int v1, F64 v2) { }

	public static bool op_Equality(F64 v1, F64 v2) { }

	public static bool op_Equality(int v1, F64 v2) { }

	public static bool op_Equality(F64 v1, int v2) { }

	public static bool op_Equality(F64 a, F32 b) { }

	public static bool op_Equality(F32 a, F64 b) { }

	public static bool op_GreaterThan(F64 v1, int v2) { }

	public static bool op_GreaterThan(int v1, F64 v2) { }

	public static bool op_GreaterThan(F64 v1, F64 v2) { }

	public static bool op_GreaterThan(F64 a, F32 b) { }

	public static bool op_GreaterThan(F32 a, F64 b) { }

	public static bool op_GreaterThanOrEqual(F64 v1, F64 v2) { }

	public static bool op_GreaterThanOrEqual(F32 a, F64 b) { }

	public static bool op_GreaterThanOrEqual(int v1, F64 v2) { }

	public static bool op_GreaterThanOrEqual(F64 v1, int v2) { }

	public static bool op_GreaterThanOrEqual(F64 a, F32 b) { }

	public static F64 op_Increment(F64 v1) { }

	public static bool op_Inequality(F32 a, F64 b) { }

	public static bool op_Inequality(F64 a, F32 b) { }

	public static bool op_Inequality(F64 v1, int v2) { }

	public static bool op_Inequality(F64 v1, F64 v2) { }

	public static bool op_Inequality(int v1, F64 v2) { }

	public static bool op_LessThan(F64 v1, int v2) { }

	public static bool op_LessThan(F32 a, F64 b) { }

	public static bool op_LessThan(F64 a, F32 b) { }

	public static bool op_LessThan(int v1, F64 v2) { }

	public static bool op_LessThan(F64 v1, F64 v2) { }

	public static bool op_LessThanOrEqual(int v1, F64 v2) { }

	public static bool op_LessThanOrEqual(F64 v1, int v2) { }

	public static bool op_LessThanOrEqual(F64 a, F32 b) { }

	public static bool op_LessThanOrEqual(F32 a, F64 b) { }

	public static bool op_LessThanOrEqual(F64 v1, F64 v2) { }

	public static F64 op_Modulus(F64 v1, F64 v2) { }

	public static F64 op_Modulus(F64 v1, int v2) { }

	public static F64 op_Modulus(int v1, F64 v2) { }

	public static F64 op_Multiply(F64 v1, F64 v2) { }

	public static F64 op_Multiply(int v1, F64 v2) { }

	public static F64 op_Multiply(F64 v1, int v2) { }

	public static F64 op_Subtraction(F64 v1, F64 v2) { }

	public static F64 op_Subtraction(int v1, F64 v2) { }

	public static F64 op_Subtraction(F64 v1, int v2) { }

	public static F64 op_UnaryNegation(F64 v1) { }

	public static F64 Pow(F64 a, F64 b) { }

	public static F64 PowFast(F64 a, F64 b) { }

	public static F64 PowFastest(F64 a, F64 b) { }

	public static F64 RadToDeg(F64 a) { }

	public static F64 Ratio(int a, int b) { }

	public static F64 Ratio10(int a) { }

	public static F64 Ratio100(int a) { }

	public static F64 Ratio1000(int a) { }

	public static F64 Rcp(F64 a) { }

	public static F64 RcpFast(F64 a) { }

	public static F64 RcpFastest(F64 a) { }

	public static F64 Round(F64 a) { }

	public static int RoundToInt(F64 a) { }

	public static F64 RSqrt(F64 a) { }

	public static F64 RSqrtFast(F64 a) { }

	public static F64 RSqrtFastest(F64 a) { }

	public static int Sign(F64 a) { }

	public static F64 Sin(F64 a) { }

	public static F64 SinFast(F64 a) { }

	public static F64 SinFastest(F64 a) { }

	public static F64 Sqrt(F64 a) { }

	public static F64 SqrtFast(F64 a) { }

	public static F64 SqrtFastest(F64 a) { }

	public static F64 SqrtPrecise(F64 a) { }

	public static F64 Tan(F64 a) { }

	public static F64 TanFast(F64 a) { }

	public static F64 TanFastest(F64 a) { }

	public void test() { }

	public void test2(ref int a, out int b) { }

	public virtual string ToString() { }

	public static F64 Truncate(F64 a) { }

	public static int TruncateToInt(F64 a) { }

}

