namespace Doozy.Runtime.Common.Extensions;

[Extension]
public static class RectTransformExtensions
{

	[Extension]
	public static RectTransform AnchorMaxToCenter(RectTransform target) { }

	[Extension]
	public static RectTransform AnchorMaxToOne(RectTransform target) { }

	[Extension]
	public static RectTransform AnchorMinToCenter(RectTransform target) { }

	[Extension]
	public static RectTransform AnchorMinToZero(RectTransform target) { }

	[Extension]
	public static RectTransform Center(RectTransform target, bool resetScaleToOne) { }

	[Extension]
	public static RectTransform CenterPivot(RectTransform target) { }

	[Extension]
	public static RectTransform Copy(RectTransform target, RectTransform from) { }

	[Extension]
	public static RectTransform ExpandToParentSize(RectTransform target, bool resetScaleToOne) { }

	[Extension]
	public static RectTransform ResetAnchoredPosition3D(RectTransform target) { }

	[Extension]
	public static RectTransform ResetLocalPosition(RectTransform target) { }

	[Extension]
	public static RectTransform ResetLocalScaleToOne(RectTransform target) { }

	[Extension]
	public static RectTransform SizeDeltaToZero(RectTransform target) { }

	[Extension]
	public static Rect ToScreenSpace(RectTransform rectTransform) { }

}

