namespace Doozy.Runtime.UIManager.Containers;

[Extension]
public static class UITooltipExtensions
{

	[Extension]
	public static T ApplyOverrideSorting(T target) { }

	[Extension]
	public static T ResetState(T tooltip) { }

	[Extension]
	public static T SetEvents(T tooltip, UnityEvent[] events) { }

	[Extension]
	public static T SetEvents(T tooltip, UnityAction[] actions) { }

	[Extension]
	public static T SetFollowTarget(T tooltip, GameObject target) { }

	[Extension]
	public static T SetFollowTargetFromUITag(T tooltip, string category, string name) { }

	[Extension]
	public static T SetKeepInScreen(T tooltip, bool keepInScreen) { }

	[Extension]
	public static T SetOverrideSorting(T target, bool overrideSortingOrder, bool apply = false) { }

	[Extension]
	public static T SetParent(T tooltip, RectTransform parent) { }

	[Extension]
	public static T SetSprites(T tooltip, Sprite[] sprites) { }

	[Extension]
	public static T SetTexts(T tooltip, String[] texts) { }

	[Extension]
	public static T SetTrigger(T tooltip, UITooltipTrigger target) { }

}

