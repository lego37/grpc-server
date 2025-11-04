namespace Doozy.Runtime.UIManager.Containers;

[Extension]
public static class UIPopupExtensions
{

	[Extension]
	public static T ApplyOverrideSorting(T popup) { }

	[Extension]
	public static T ResetState(T popup) { }

	[Extension]
	public static T SetEvents(T popup, UnityEvent[] events) { }

	[Extension]
	public static T SetEvents(T popup, UnityAction[] actions) { }

	[Extension]
	public static T SetOverrideSorting(T popup, bool overrideSortingOrder, bool apply = false) { }

	[Extension]
	public static T SetParent(T popup, RectTransform parent) { }

	[Extension]
	public static T SetSprites(T popup, Sprite[] sprites) { }

	[Extension]
	public static T SetTexts(T popup, String[] texts) { }

	[Extension]
	public static T ShowFromQueue(T popup, string queueName = "Default") { }

}

