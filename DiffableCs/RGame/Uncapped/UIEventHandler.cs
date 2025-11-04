namespace Uncapped;

public class UIEventHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
{
	public UnityEvent EnableEvent; //Field offset: 0x20
	public UnityEvent PointerHoverEvent; //Field offset: 0x28

	public UIEventHandler() { }

	protected void OnEnable() { }

	private override void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) { }

}

