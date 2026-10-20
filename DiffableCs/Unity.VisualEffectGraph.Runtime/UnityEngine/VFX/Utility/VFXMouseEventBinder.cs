namespace UnityEngine.VFX.Utility;

[RequireComponent(typeof(Collider))]
internal class VFXMouseEventBinder : VFXEventBinderBase
{
	internal enum Activation
	{
		OnMouseUp = 0,
		OnMouseDown = 1,
		OnMouseEnter = 2,
		OnMouseExit = 3,
		OnMouseOver = 4,
		OnMouseDrag = 5,
	}

	public Activation activation; //Field offset: 0x38
	private ExposedProperty position; //Field offset: 0x40
	[Tooltip("Computes intersection in world space and sets it to the position EventAttribute")]
	public bool RaycastMousePosition; //Field offset: 0x48
	private InputAction mouseDown; //Field offset: 0x50
	private InputAction mouseUp; //Field offset: 0x58
	private InputAction mouseDragStart; //Field offset: 0x60
	private InputAction mouseDragStop; //Field offset: 0x68
	private InputAction mouseEnter; //Field offset: 0x70
	private bool mouseOver; //Field offset: 0x78
	private bool drag; //Field offset: 0x79

	public VFXMouseEventBinder() { }

	[CompilerGenerated]
	private void <Awake>b__12_0(CallbackContext ctx) { }

	[CompilerGenerated]
	private void <Awake>b__12_1(CallbackContext ctx) { }

	private void Awake() { }

	private void DoOnMouseDown() { }

	private void DoOnMouseDrag() { }

	private void DoOnMouseEnter() { }

	private void DoOnMouseExit() { }

	private void DoOnMouseOver() { }

	private void DoOnMouseUp() { }

	private static Vector2 GetMousePosition() { }

	private void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnMouseDown() { }

	private void OnMouseDrag() { }

	private void OnMouseEnter() { }

	private void OnMouseExit() { }

	private void OnMouseOver() { }

	private void OnMouseUp() { }

	private void RayCastAndTriggerEvent(Action trigger) { }

	private void RayCastDrag() { }

	private void RaycastMainCamera() { }

	protected virtual void SetEventAttribute(Object[] parameters) { }

}

