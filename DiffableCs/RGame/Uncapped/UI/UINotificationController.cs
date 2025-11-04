namespace Uncapped.UI;

public class UINotificationController : MonoBehaviour, IUIRoot
{
	private SignalRouter _signalRouter; //Field offset: 0x20
	private MatchmakingNotification _matchmakingNotification; //Field offset: 0x28
	[SerializeField]
	private CustomGameNotification _customGameNotification; //Field offset: 0x30
	private Dictionary<UIObject, IUINotification> _activeNotifications; //Field offset: 0x38

	private override Transform Uncapped.UI.IUIRoot.Root
	{
		private get { } //Length: 78
	}

	public UINotificationController() { }

	private void DismissAll() { }

	public void Init(IMenuDependenciesProvider menuDependencies) { }

	protected void OnDestroy() { }

	private void OnDismissAllNotificationSignal(DismissAllUINotificationsSignal data) { }

	private void OnDismissNotificationSignal(DismissUINotificationSignal data) { }

	private void OnNotificationSignal(UINotificationDataSignal data) { }

	private override Transform Uncapped.UI.IUIRoot.get_Root() { }

}

