namespace Uncapped.UI;

public class UIShowTooltip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IReleaseHandler
{
	[SerializeField]
	private UIView _view; //Field offset: 0x20
	private bool _enableHover; //Field offset: 0x28

	[Tooltip("Shown in inspector editor preview debugging only. This value will not be saved.")]
	public bool EnableHover
	{
		 get { } //Length: 5
		 set { } //Length: 57
	}

	public UIShowTooltip() { }

	public bool get_EnableHover() { }

	private void InstantHide() { }

	protected void OnDisable() { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public void set_EnableHover(bool value) { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

