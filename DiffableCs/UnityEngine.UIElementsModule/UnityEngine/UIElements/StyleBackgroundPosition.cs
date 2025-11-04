namespace UnityEngine.UIElements;

public struct StyleBackgroundPosition : IStyleValue<BackgroundPosition>, IEquatable<StyleBackgroundPosition>
{
	private BackgroundPosition m_Value; //Field offset: 0x0
	private StyleKeyword m_Keyword; //Field offset: 0xC

	public override StyleKeyword keyword
	{
		 get { } //Length: 6
	}

	public override BackgroundPosition value
	{
		 get { } //Length: 58
	}

	public StyleBackgroundPosition(BackgroundPosition v) { }

	public StyleBackgroundPosition(StyleKeyword keyword) { }

	internal StyleBackgroundPosition(BackgroundPosition v, StyleKeyword keyword) { }

	public override bool Equals(StyleBackgroundPosition other) { }

	public virtual bool Equals(object obj) { }

	public override StyleKeyword get_keyword() { }

	public override BackgroundPosition get_value() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(StyleBackgroundPosition lhs, StyleBackgroundPosition rhs) { }

	public static StyleBackgroundPosition op_Implicit(StyleKeyword keyword) { }

	public static StyleBackgroundPosition op_Implicit(BackgroundPosition v) { }

	public virtual string ToString() { }

}

