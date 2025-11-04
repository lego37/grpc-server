namespace Doozy.Runtime.UIManager.Triggers;

[AddComponentMenu("UI/Triggers/PointerDoubleClick")]
public class PointerDoubleClickTrigger : SignalProvider, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public const float k_DoubleClickRegisterInterval = 0,3; //Field offset: 0x0
	public PointerEventDataEvent OnTrigger; //Field offset: 0x68
	private bool m_ClickedOnce; //Field offset: 0x70
	private float m_ClickTime; //Field offset: 0x74

	public PointerDoubleClickTrigger() { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void Reset() { }

}

