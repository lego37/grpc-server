namespace FixMath;

public struct F32 : IComparable<F32>, IEquatable<F32>
{
	public int Raw; //Field offset: 0x0

	public double Double
	{
		 get { } //Length: 17
	}

	public static F32 E
	{
		 get { } //Length: 6
	}

	public float Float
	{
		 get { } //Length: 16
	}

	public static F32 Half
	{
		 get { } //Length: 6
	}

	public static F32 MaxValue
	{
		 get { } //Length: 6
	}

	public static F32 MinValue
	{
		 get { } //Length: 6
	}

	public static F32 Neg1
	{
		 get { } //Length: 6
	}

	public static F32 One
	{
		 get { } //Length: 6
	}

	public static F32 Pi
	{
		 get { } //Length: 6
	}

	public static F32 Pi2
	{
		 get { } //Length: 6
	}

	public static F32 PiHalf
	{
		 get { } //Length: 6
	}

	public static F32 Two
	{
		 get { } //Length: 6
	}

	public static F32 Zero
	{
		 get { } //Length: 3
	}

	public F32(F64 v) { }

	public F32(int v) { }

	public F32(float v) { }

	public F32(double v) { }

	public static F32 Abs(F32 a) { }

	public static F32 Acos(F32 a) { }

	public static F32 AcosFast(F32 a) { }

	public static F32 AcosFastest(F32 a) { }

	public static F32 Asin(F32 a) { }

	public static F32 AsinFast(F32 a) { }

	public static F32 AsinFastest(F32 a) { }

	public static F32 Atan(F32 a) { }

	public static F32 Atan2(F32 y, F32 x) { }

	public static F32 Atan2Fast(F32 y, F32 x) { }

	public static F32 Atan2Fastest(F32 y, F32 x) { }

	public static F32 AtanFast(F32 a) { }

	public static F32 AtanFastest(F32 a) { }

	public static F32 Ceil(F32 a) { }

	public static int CeilToInt(F32 a) { }

	public static F32 Clamp(F32 a, F32 min, F32 max) { }

	public override int CompareTo(F32 other) { }

	public static F32 Cos(F32 a) { }

	public static F32 CosFast(F32 a) { }

	public static F32 CosFastest(F32 a) { }

	public static F32 DegToRad(F32 a) { }

	public static F32 Div(F32 a, F32 b) { }

	public static F32 Div2(F32 a) { }

	public static F32 DivFast(F32 a, F32 b) { }

	public static F32 DivFastest(F32 a, F32 b) { }

	public override bool Equals(F32 other) { }

	public virtual bool Equals(object obj) { }

	public static F32 Exp(F32 a) { }

	public static F32 Exp2(F32 a) { }

	public static F32 Exp2Fast(F32 a) { }

	public static F32 Exp2Fastest(F32 a) { }

	public static F32 ExpFast(F32 a) { }

	public static F32 ExpFastest(F32 a) { }

	public static F32 Fract(F32 a) { }

	public static F32 FromDouble(double v) { }

	public static F32 FromF64(F64 v) { }

	public static F32 FromFloat(float v) { }

	public static F32 FromInt(int v) { }

	public static F32 FromRaw(int raw) { }

	public double get_Double() { }

	public static F32 get_E() { }

	public float get_Float() { }

	public static F32 get_Half() { }

	public static F32 get_MaxValue() { }

	public static F32 get_MinValue() { }

	public static F32 get_Neg1() { }

	public static F32 get_One() { }

	public static F32 get_Pi() { }

	public static F32 get_Pi2() { }

	public static F32 get_PiHalf() { }

	public static F32 get_Two() { }

	public static F32 get_Zero() { }

	public virtual int GetHashCode() { }

	public static F32 Lerp(F32 a, F32 b, F32 t) { }

	public static F32 Log(F32 a) { }

	public static F32 Log2(F32 a) { }

	public static F32 Log2Fast(F32 a) { }

	public static F32 Log2Fastest(F32 a) { }

	public static F32 LogFast(F32 a) { }

	public static F32 LogFastest(F32 a) { }

	public static F32 Max(F32 a, F32 b) { }

	public static F32 Min(F32 a, F32 b) { }

	public static F32 Nabs(F32 a) { }

	public static F32 op_Addition(F32 v1, int v2) { }

	public static F32 op_Addition(F32 v1, F32 v2) { }

	public static F32 op_Addition(int v1, F32 v2) { }

	public static F32 op_Decrement(F32 v1) { }

	public static F32 op_Division(F32 v1, F32 v2) { }

	public static F32 op_Division(F32 v1, int v2) { }

	public static F32 op_Division(int v1, F32 v2) { }

	public static bool op_Equality(F32 v1, F32 v2) { }

	public static bool op_Equality(F32 v1, int v2) { }

	public static bool op_Equality(int v1, F32 v2) { }

	public static bool op_GreaterThan(int v1, F32 v2) { }

	public static bool op_GreaterThan(F32 v1, F32 v2) { }

	public static bool op_GreaterThan(F32 v1, int v2) { }

	public static bool op_GreaterThanOrEqual(int v1, F32 v2) { }

	public static bool op_GreaterThanOrEqual(F32 v1, int v2) { }

	public static bool op_GreaterThanOrEqual(F32 v1, F32 v2) { }

	public static F32 op_Increment(F32 v1) { }

	public static bool op_Inequality(F32 v1, int v2) { }

	public static bool op_Inequality(int v1, F32 v2) { }

	public static bool op_Inequality(F32 v1, F32 v2) { }

	public static bool op_LessThan(int v1, F32 v2) { }

	public static bool op_LessThan(F32 v1, int v2) { }

	public static bool op_LessThan(F32 v1, F32 v2) { }

	public static bool op_LessThanOrEqual(int v1, F32 v2) { }

	public static bool op_LessThanOrEqual(F32 v1, int v2) { }

	public static bool op_LessThanOrEqual(F32 v1, F32 v2) { }

	public static F32 op_Modulus(F32 v1, int v2) { }

	public static F32 op_Modulus(int v1, F32 v2) { }

	public static F32 op_Modulus(F32 v1, F32 v2) { }

	public static F32 op_Multiply(F32 v1, int v2) { }

	public static F32 op_Multiply(F32 v1, F32 v2) { }

	public static F32 op_Multiply(int v1, F32 v2) { }

	public static F32 op_Subtraction(int v1, F32 v2) { }

	public static F32 op_Subtraction(F32 v1, int v2) { }

	public static F32 op_Subtraction(F32 v1, F32 v2) { }

	public static F32 op_UnaryNegation(F32 v1) { }

	public static F32 Pow(F32 a, F32 b) { }

	public static F32 PowFast(F32 a, F32 b) { }

	public static F32 PowFastest(F32 a, F32 b) { }

	public static F32 RadToDeg(F32 a) { }

	public static F32 Ratio(int a, int b) { }

	public static F32 Ratio10(int a) { }

	public static F32 Ratio100(int a) { }

	public static F32 Ratio1000(int a) { }

	public static F32 Rcp(F32 a) { }

	public static F32 RcpFast(F32 a) { }

	public static F32 RcpFastest(F32 a) { }

	public static F32 Round(F32 a) { }

	public static int RoundToInt(F32 a) { }

	public static F32 RSqrt(F32 a) { }

	public static F32 RSqrtFast(F32 a) { }

	public static F32 RSqrtFastest(F32 a) { }

	public static int Sign(F32 a) { }

	public static F32 Sin(F32 a) { }

	public static F32 SinFast(F32 a) { }

	public static F32 SinFastest(F32 a) { }

	public static F32 Sqrt(F32 a) { }

	public static F32 SqrtFast(F32 a) { }

	public static F32 SqrtFastest(F32 a) { }

	public static F32 SqrtPrecise(F32 a) { }

	public static F32 Tan(F32 a) { }

	public static F32 TanFast(F32 a) { }

	public static F32 TanFastest(F32 a) { }

	public virtual string ToString() { }

	public static F32 Truncate(F32 a) { }

	public static int TruncateToInt(F32 a) { }

}

