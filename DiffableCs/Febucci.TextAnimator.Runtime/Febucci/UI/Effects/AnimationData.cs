namespace Febucci.UI.Effects;

public class AnimationData
{
	[FloatCurveProperty]
	public FloatCurve movementX; //Field offset: 0x10
	[FloatCurveProperty]
	public FloatCurve movementY; //Field offset: 0x28
	[FloatCurveProperty]
	public FloatCurve movementZ; //Field offset: 0x40
	[FloatCurveProperty]
	public FloatCurve scaleX; //Field offset: 0x58
	[FloatCurveProperty]
	public FloatCurve scaleY; //Field offset: 0x70
	[FloatCurveProperty]
	public FloatCurve rotX; //Field offset: 0x88
	[FloatCurveProperty]
	public FloatCurve rotY; //Field offset: 0xA0
	[FloatCurveProperty]
	public FloatCurve rotZ; //Field offset: 0xB8
	[ColorCurveProperty]
	public ColorCurve colorCurve; //Field offset: 0xD0
	private Vector3 movement; //Field offset: 0xE8
	private Vector2 scale; //Field offset: 0xF4
	private Quaternion rot; //Field offset: 0xFC

	public AnimationData() { }

	public bool TryCalculatingColor(CharacterData character, float timePassed, float weight, out Color32 color) { }

	public bool TryCalculatingMatrix(CharacterData character, float timePassed, float weight, out Matrix4x4 matrix, out Vector3 offset) { }

}

