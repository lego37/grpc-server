namespace Doozy.Runtime.Common.Utils;

[Extension]
public static class LayoutUtils
{

	[Extension]
	public static bool ContainsLayoutGroup(RectTransform target) { }

	[Extension]
	public static LayoutGroup GetLayoutGroupInParent(RectTransform target) { }

	[Extension]
	public static UIBehaviourHandler GetUIBehaviourHandler(RectTransform target) { }

	[Extension]
	public static UIBehaviourHandler GetUIBehaviourHandler(LayoutGroup target) { }

	[Extension]
	public static bool IsInLayoutGroup(RectTransform target) { }

}

