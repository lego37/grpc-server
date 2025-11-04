namespace System;

[IsReadOnly]
public struct Half : IComparable, IFormattable, IComparable<Half>, IEquatable<Half>
{
	private class Helpers
	{
		public const ulong DoubleSignMask = 9223372036854775808; //Field offset: 0x0
		public const int HalfExponentShift = 10; //Field offset: 0x0
		public const ushort HalfExponentMask = 31744; //Field offset: 0x0
		public const int HalfSignShift = 15; //Field offset: 0x0
		public const ushort HalfSignMask = 32768; //Field offset: 0x0
		public const int SingleSignificandShift = 0; //Field offset: 0x0
		public const uint SingleSignificandMask = 8388607; //Field offset: 0x0
		public const int SingleExponentShift = 23; //Field offset: 0x0
		public const int SingleExponentMask = 2139095040; //Field offset: 0x0
		public const int SingleSignShift = 31; //Field offset: 0x0
		public const uint SingleSignMask = 2147483648; //Field offset: 0x0
		public const int DoubleSignificandShift = 0; //Field offset: 0x0
		public const ulong DoubleSignificandMask = 4503599627370495; //Field offset: 0x0
		public const int DoubleExponentShift = 52; //Field offset: 0x0
		public const long DoubleExponentMask = 9218868437227405312; //Field offset: 0x0
		public const int DoubleSignShift = 63; //Field offset: 0x0
		public const ushort HalfSignificandMask = 1023; //Field offset: 0x0
		public const int HalfSignificandShift = 0; //Field offset: 0x0

		private static ReadOnlySpan<Byte> Log2DeBruijn
		{
			private get { } //Length: 86
		}

		public Helpers() { }

		public static double CreateDouble(ulong value) { }

		public static double CreateDouble(bool sign, ushort exp, ulong sig) { }

		public static double CreateDoubleNaN(bool sign, ulong significand) { }

		public static Half CreateHalf(ushort value) { }

		public static Half CreateHalf(bool sign, ushort exp, ushort sig) { }

		public static Half CreateHalfNaN(bool sign, ulong significand) { }

		public static float CreateSingle(uint value) { }

		public static float CreateSingle(bool sign, byte exp, uint sig) { }

		public static float CreateSingleNaN(bool sign, ulong significand) { }

		private static ReadOnlySpan<Byte> get_Log2DeBruijn() { }

		public static float Int32BitsToSingle(int value) { }

		public static int LeadingZeroCount(uint value) { }

		public static int LeadingZeroCount(ulong value) { }

		private static int Log2SoftwareFallback(uint value) { }

		public static uint ShiftRightJam(uint i, int dist) { }

		public static ulong ShiftRightJam(ulong l, int dist) { }

		public static int SingleToInt32Bits(float value) { }

		public static ushort ToUInt16(Half value) { }

		public static uint ToUInt32(float value) { }

		public static ulong ToUInt64(double value) { }

	}

	private const NumberStyles DefaultParseStyle = 231; //Field offset: 0x0
	public static readonly Half Epsilon; //Field offset: 0x0
	private const uint IllegalValueToUInt32 = 0; //Field offset: 0x0
	private const int IllegalValueToInt32 = -2147483648; //Field offset: 0x0
	private const ulong IllegalValueToUInt64 = 0; //Field offset: 0x0
	private const long IllegalValueToInt64 = -9223372036854775808; //Field offset: 0x0
	private const ushort MaxValueBits = 31743; //Field offset: 0x0
	private const ushort MinValueBits = 64511; //Field offset: 0x0
	private const ushort NegativeQNaNBits = 65024; //Field offset: 0x0
	private const ushort PositiveQNaNBits = 32256; //Field offset: 0x0
	private const ushort PositiveInfinityBits = 31744; //Field offset: 0x0
	private const ushort EpsilonBits = 1; //Field offset: 0x0
	private const ushort NegativeZeroBits = 32768; //Field offset: 0x0
	private const ushort NegativeInfinityBits = 64512; //Field offset: 0x0
	private const ushort MaxSignificand = 1023; //Field offset: 0x0
	private const ushort SignMask = 32768; //Field offset: 0x0
	private const ushort SignShift = 15; //Field offset: 0x0
	private const ushort PositiveZeroBits = 0; //Field offset: 0x0
	private const ushort ExponentShift = 10; //Field offset: 0x0
	private const ushort SignificandMask = 1023; //Field offset: 0x0
	private const ushort SignificandShift = 0; //Field offset: 0x0
	private const ushort ExponentMask = 31744; //Field offset: 0x0
	private const ushort MaxSign = 1; //Field offset: 0x0
	private const ushort MinExponent = 0; //Field offset: 0x0
	private const ushort MaxExponent = 31; //Field offset: 0x0
	private const ushort MinSignificand = 0; //Field offset: 0x0
	private const ushort MinSign = 0; //Field offset: 0x0
	public static readonly Half PositiveInfinity; //Field offset: 0x2
	public static readonly Half NegativeInfinity; //Field offset: 0x4
	public static readonly Half NaN; //Field offset: 0x6
	public static readonly Half MinValue; //Field offset: 0x8
	public static readonly Half MaxValue; //Field offset: 0xA
	private static readonly Half PositiveZero; //Field offset: 0xC
	private static readonly Half NegativeZero; //Field offset: 0xE
	private readonly ushort m_value; //Field offset: 0x0

	private sbyte Exponent
	{
		private get { } //Length: 10
	}

	private ushort Significand
	{
		private get { } //Length: 12
	}

	private static Half() { }

	private Half(ushort value) { }

	private Half(bool sign, ushort exp, ushort sig) { }

	private static bool AreZero(Half left, Half right) { }

	public override int CompareTo(Half other) { }

	[NullableContext(2)]
	public override int CompareTo(object obj) { }

	public override bool Equals(Half other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	private sbyte get_Exponent() { }

	private ushort get_Significand() { }

	public virtual int GetHashCode() { }

	public static bool IsFinite(Half value) { }

	public static bool IsInfinity(Half value) { }

	public static bool IsNaN(Half value) { }

	private static bool IsNaNOrZero(Half value) { }

	public static bool IsNegative(Half value) { }

	public static bool IsNegativeInfinity(Half value) { }

	public static bool IsNormal(Half value) { }

	public static bool IsPositiveInfinity(Half value) { }

	public static bool IsSubnormal(Half value) { }

	private static ValueTuple<Int32, UInt32> NormSubnormalF16Sig(uint sig) { }

	public static bool op_Equality(Half left, Half right) { }

	public static Half op_Explicit(float value) { }

	public static Half op_Explicit(double value) { }

	public static bool op_GreaterThan(Half left, Half right) { }

	public static bool op_GreaterThanOrEqual(Half left, Half right) { }

	public static double op_Implicit(Half value) { }

	public static float op_Implicit(Half value) { }

	public static bool op_Inequality(Half left, Half right) { }

	public static bool op_LessThan(Half left, Half right) { }

	public static bool op_LessThanOrEqual(Half left, Half right) { }

	public static Half op_UnaryNegation(Half value) { }

	public static Half op_UnaryPlus(Half value) { }

	public static Half Parse(ReadOnlySpan<Char> s, NumberStyles style = 231, IFormatProvider formatProvider = null) { }

	public static Half Parse(string s, NumberStyles style = 231, IFormatProvider formatProvider = null) { }

	private static ushort RoundPackToHalf(bool sign, short exp, ushort sig) { }

	private static ushort StripSign(Half value) { }

	public virtual string ToString() { }

	[NullableContext(2)]
	public override string ToString(string format = null, IFormatProvider formatProvider = null) { }

	public bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format, IFormatProvider formatProvider) { }

	public static bool TryParse(string s, NumberStyles style, IFormatProvider formatProvider, out Half result) { }

	public static bool TryParse(string s, out Half result) { }

	public static bool TryParse(ReadOnlySpan<Char> s, NumberStyles style, IFormatProvider formatProvider, out Half result) { }

	public static bool TryParse(ReadOnlySpan<Char> s, out Half result) { }

}

