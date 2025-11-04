namespace UnityEngine.UI.Extensions;

[Extension]
public static class UIExtensionMethods
{

	[Extension]
	public static Camera GetEventCamera(Canvas input) { }

	[Extension]
	public static Canvas GetParentCanvas(RectTransform rt) { }

	[Extension]
	public static Vector2 TransformInputBasedOnCanvasType(Vector2 input, Canvas canvas) { }

	[Extension]
	public static Vector3 TransformInputBasedOnCanvasType(Vector2 input, RectTransform rt) { }

}

