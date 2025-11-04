namespace UnityEngine.UIElements;

public struct StyleBackground : IStyleValue<Background>, IEquatable<StyleBackground>
{
	private Background m_Value; //Field offset: 0x0
	private StyleKeyword m_Keyword; //Field offset: 0x20

	public override StyleKeyword keyword
	{
		 get { } //Length: 6
	}

	public override Background value
	{
		 get { } //Length: 41
	}

	public StyleBackground(Background v) { }

	public StyleBackground(Texture2D v) { }

	public StyleBackground(VectorImage v) { }

	public StyleBackground(StyleKeyword keyword) { }

	internal StyleBackground(Texture2D v, StyleKeyword keyword) { }

	internal StyleBackground(Sprite v, StyleKeyword keyword) { }

	internal StyleBackground(VectorImage v, StyleKeyword keyword) { }

	internal StyleBackground(Background v, StyleKeyword keyword) { }

	public override bool Equals(StyleBackground other) { }

	public virtual bool Equals(object obj) { }

	public override StyleKeyword get_keyword() { }

	public override Background get_value() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(StyleBackground lhs, StyleBackground rhs) { }

	public static StyleBackground op_Implicit(StyleKeyword keyword) { }

	public virtual string ToString() { }

}

