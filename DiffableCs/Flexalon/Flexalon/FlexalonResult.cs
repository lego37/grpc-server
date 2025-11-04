namespace Flexalon;

[DisallowMultipleComponent]
[ExecuteAlways]
public class FlexalonResult : MonoBehaviour
{
	public Transform Parent; //Field offset: 0x20
	public int SiblingIndex; //Field offset: 0x28
	public Vector3 LayoutPosition; //Field offset: 0x2C
	public Quaternion LayoutRotation; //Field offset: 0x38
	public Bounds AdapterBounds; //Field offset: 0x48
	public Bounds LayoutBounds; //Field offset: 0x60
	public Bounds RotatedAndScaledBounds; //Field offset: 0x78
	public Vector3 ComponentScale; //Field offset: 0x90
	public Vector3 FillSize; //Field offset: 0x9C
	public Vector3 ShrinkSize; //Field offset: 0xA8
	public Vector3 TargetPosition; //Field offset: 0xB4
	public Quaternion TargetRotation; //Field offset: 0xC0
	public Vector3 TargetScale; //Field offset: 0xD0
	public Vector3 TargetRectSize; //Field offset: 0xDC
	public Vector3 TransformPosition; //Field offset: 0xE8
	public Quaternion TransformRotation; //Field offset: 0xF4
	public Vector3 TransformScale; //Field offset: 0x104
	public Vector2 TransformRectSize; //Field offset: 0x110

	public FlexalonResult() { }

	private void Awake() { }

}

