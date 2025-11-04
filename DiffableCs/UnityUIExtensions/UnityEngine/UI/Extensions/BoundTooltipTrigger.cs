namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Bound Tooltip/Bound Tooltip Trigger")]
public class BoundTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	[TextArea]
	public string text; //Field offset: 0x20
	public bool useMousePosition; //Field offset: 0x28
	public Vector3 offset; //Field offset: 0x2C

	public BoundTooltipTrigger() { }

	public override void OnDeselect(BaseEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnSelect(BaseEventData eventData) { }

	private void StartHover(Vector3 position) { }

	private void StopHover() { }

}

