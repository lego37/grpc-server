namespace UnityEngine.UIElements;

[DefaultMember("Item")]
public struct VisualElementStyleSheetSet : IEquatable<VisualElementStyleSheetSet>
{
	private readonly VisualElement m_Element; //Field offset: 0x0

	public int count
	{
		 get { } //Length: 89
	}

	public StyleSheet Item
	{
		 get { } //Length: 201
	}

	internal VisualElementStyleSheetSet(VisualElement element) { }

	public void Add(StyleSheet styleSheet) { }

	public bool Contains(StyleSheet styleSheet) { }

	public override bool Equals(VisualElementStyleSheetSet other) { }

	public virtual bool Equals(object obj) { }

	public int get_count() { }

	public StyleSheet get_Item(int index) { }

	public virtual int GetHashCode() { }

	public bool Remove(StyleSheet styleSheet) { }

}

