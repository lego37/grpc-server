namespace Febucci.UI.Styles;

public struct Style
{
	public string styleTag; //Field offset: 0x0
	[TextArea]
	public string openingTag; //Field offset: 0x8
	[TextArea]
	public string closingTag; //Field offset: 0x10

	public Style(string styleTag, string openingTag, string closingTag) { }

}

