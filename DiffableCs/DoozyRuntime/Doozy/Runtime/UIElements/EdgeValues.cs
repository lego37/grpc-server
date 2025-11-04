namespace Doozy.Runtime.UIElements;

public struct EdgeValues : IEquatable<EdgeValues>
{
	private static readonly EdgeValues ZeroValues; //Field offset: 0x0
	private static readonly EdgeValues OneValues; //Field offset: 0x10
	private static readonly EdgeValues OneLeftRightValues; //Field offset: 0x20
	private static readonly EdgeValues OneTopBottomValues; //Field offset: 0x30
	private static readonly EdgeValues TwoValues; //Field offset: 0x40
	private static readonly EdgeValues TwoLeftRightValues; //Field offset: 0x50
	private static readonly EdgeValues TwoTopBottomValues; //Field offset: 0x60
	private static readonly EdgeValues ThreeValues; //Field offset: 0x70
	private static readonly EdgeValues ThreeLeftRightValues; //Field offset: 0x80
	private static readonly EdgeValues ThreeTopBottomValues; //Field offset: 0x90
	private static readonly EdgeValues FourValues; //Field offset: 0xA0
	private static readonly EdgeValues FourLeftRightValues; //Field offset: 0xB0
	private static readonly EdgeValues FourTopBottomValues; //Field offset: 0xC0
	public float Left; //Field offset: 0x0
	public float Top; //Field offset: 0x4
	public float Right; //Field offset: 0x8
	public float Bottom; //Field offset: 0xC

	public static EdgeValues four
	{
		 get { } //Length: 99
	}

	public static EdgeValues fourLeftRight
	{
		 get { } //Length: 99
	}

	public static EdgeValues fourTopBottom
	{
		 get { } //Length: 99
	}

	public static EdgeValues one
	{
		 get { } //Length: 96
	}

	public static EdgeValues oneLeftRight
	{
		 get { } //Length: 96
	}

	public static EdgeValues oneTopBottom
	{
		 get { } //Length: 96
	}

	public static EdgeValues three
	{
		 get { } //Length: 96
	}

	public static EdgeValues threeLeftRight
	{
		 get { } //Length: 99
	}

	public static EdgeValues threeTopBottom
	{
		 get { } //Length: 99
	}

	public static EdgeValues two
	{
		 get { } //Length: 96
	}

	public static EdgeValues twoLeftRight
	{
		 get { } //Length: 96
	}

	public static EdgeValues twoTopBottom
	{
		 get { } //Length: 96
	}

	public static EdgeValues zero
	{
		 get { } //Length: 95
	}

	private static EdgeValues() { }

	public EdgeValues(float left, float top, float right, float bottom) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(EdgeValues other) { }

	public static EdgeValues get_four() { }

	public static EdgeValues get_fourLeftRight() { }

	public static EdgeValues get_fourTopBottom() { }

	public static EdgeValues get_one() { }

	public static EdgeValues get_oneLeftRight() { }

	public static EdgeValues get_oneTopBottom() { }

	public static EdgeValues get_three() { }

	public static EdgeValues get_threeLeftRight() { }

	public static EdgeValues get_threeTopBottom() { }

	public static EdgeValues get_two() { }

	public static EdgeValues get_twoLeftRight() { }

	public static EdgeValues get_twoTopBottom() { }

	public static EdgeValues get_zero() { }

	public virtual int GetHashCode() { }

	public static EdgeValues op_Addition(EdgeValues a, EdgeValues b) { }

	public static EdgeValues op_Division(EdgeValues a, int value) { }

	public static EdgeValues op_Division(EdgeValues a, float value) { }

	public static bool op_Equality(EdgeValues a, EdgeValues b) { }

	public static bool op_Inequality(EdgeValues a, EdgeValues b) { }

	public static EdgeValues op_Multiply(float value, EdgeValues a) { }

	public static EdgeValues op_Multiply(EdgeValues a, float value) { }

	public static EdgeValues op_Multiply(EdgeValues a, int value) { }

	public static EdgeValues op_Multiply(int value, EdgeValues a) { }

	public static EdgeValues op_Subtraction(EdgeValues a, EdgeValues b) { }

	public static EdgeValues op_UnaryNegation(EdgeValues a) { }

	public EdgeValues Set(float newLeft, float newTop, float newRight, float newBottom) { }

	public EdgeValues SetBottom(float newBottom) { }

	public EdgeValues SetLeft(float newLeft) { }

	public EdgeValues SetRight(float newRight) { }

	public EdgeValues SetTop(float newTop) { }

	public virtual string ToString() { }

	public string ToString(bool verbose) { }

}

