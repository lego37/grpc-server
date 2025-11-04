namespace Flexalon;

internal class FlexalonRaycaster
{
	public Vector3 hitPosition; //Field offset: 0x10
	private int _raycastFrame; //Field offset: 0x1C
	private FlexalonInteractable _hitInteractable; //Field offset: 0x20
	private readonly Dictionary<GameObject, FlexalonInteractable> _handles; //Field offset: 0x28
	private List<RaycastResult> _graphicRaycastResult; //Field offset: 0x30
	private RaycastHit[] _raycastHits; //Field offset: 0x38

	public FlexalonRaycaster() { }

	public bool IsHit(Vector3 uiPointer, Ray ray, FlexalonInteractable interactable) { }

	private void RaycastPhysics(Ray ray, ref float minDistance) { }

	private void RaycastUI(Vector3 uiPointer, ref float minDistance) { }

	public void Register(FlexalonInteractable interactable) { }

	public void Unregister(FlexalonInteractable interactable) { }

}

