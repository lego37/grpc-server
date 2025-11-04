namespace Doozy.Runtime.Colors;

[Extension]
public static class SelectableColorExtensions
{

	[Extension]
	public static T SetDisabledColor(T target, Color color) { }

	[Extension]
	public static T SetDisabledColor(T target, Color colorOnDark, Color colorOnLight) { }

	[Extension]
	public static T SetHighlightedColor(T target, Color color) { }

	[Extension]
	public static T SetHighlightedColor(T target, Color colorOnDark, Color colorOnLight) { }

	[Extension]
	public static T SetNormalColor(T target, Color color) { }

	[Extension]
	public static T SetNormalColor(T target, Color colorOnDark, Color colorOnLight) { }

	[Extension]
	public static T SetPressedColor(T target, Color color) { }

	[Extension]
	public static T SetPressedColor(T target, Color colorOnDark, Color colorOnLight) { }

	[Extension]
	public static T SetSelectedColor(T target, Color color) { }

	[Extension]
	public static T SetSelectedColor(T target, Color colorOnDark, Color colorOnLight) { }

	[Extension]
	public static T SetState(T target, SelectionState state) { }

}

