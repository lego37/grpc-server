namespace Doozy.Runtime.Reactor;

public static class Reactor
{

	public static ColorReaction To(PropertyGetter<Color> getter, PropertySetter<Color> setter, Color targetValue, float duration, bool relative = false, bool startReaction = false) { }

	public static FloatReaction To(PropertyGetter<Single> getter, PropertySetter<Single> setter, float targetValue, float duration, bool relative = false, bool startReaction = false) { }

	public static IntReaction To(PropertyGetter<Int32> getter, PropertySetter<Int32> setter, int targetValue, float duration, bool relative = false, bool startReaction = false) { }

	public static Vector2Reaction To(PropertyGetter<Vector2> getter, PropertySetter<Vector2> setter, Vector2 targetValue, float duration, bool relative = false, bool startReaction = false) { }

	public static Vector3Reaction To(PropertyGetter<Vector3> getter, PropertySetter<Vector3> setter, Vector3 targetValue, float duration, bool relative = false, bool startReaction = false) { }

}

