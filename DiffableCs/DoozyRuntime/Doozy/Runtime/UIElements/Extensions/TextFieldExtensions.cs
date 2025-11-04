namespace Doozy.Runtime.UIElements.Extensions;

[Extension]
public static class TextFieldExtensions
{

	[Extension]
	public static T SetDoubleClickSelectsWord(T target, bool doubleClickSelectsWord) { }

	[Extension]
	public static T SetIsDelayed(T target, bool isDelayed) { }

	[Extension]
	public static T SetIsPasswordField(T target, bool isPasswordField) { }

	[Extension]
	public static T SetIsReadOnly(T target, bool isReadOnly) { }

	[Extension]
	public static T SetMaskChar(T target, char maskChar) { }

	[Extension]
	public static T SetMaxLength(T target, int maxLength) { }

	[Extension]
	public static T SetMultiline(T target, bool multiline) { }

	[Extension]
	public static T SetTripleClickSelectsLine(T target, bool tripleClickSelectsLine) { }

}

