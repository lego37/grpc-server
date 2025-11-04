namespace Uncapped.UI;

[RequireComponent(typeof(FriendPagerVM))]
public class UIFriendsListMainScreen : ViewModel, IInjectMenuDependencies
{
	private IUIObjectPool _pool; //Field offset: 0x50
	private SignalRouter _signalRouter; //Field offset: 0x58
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0x60
	private UncappedSteamFriends _steamFriends; //Field offset: 0x68
	private AccountService _accountService; //Field offset: 0x70
	[SerializeField]
	private UIFriendVMContainer _itemContainer; //Field offset: 0x78
	private FriendPagerVM _pagerVM; //Field offset: 0x80

	public UIFriendsListMainScreen() { }

	public virtual void Create() { }

	public virtual void Initialize() { }

	private void OnFriendsChanged() { }

	private void OnMatchmakingSignal(MatchmakingStatusSignal data) { }

	private void OnServerFlagsUpdated(ServerFlags serverFlags) { }

	private void OnServerStateUpdated() { }

	public virtual void Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

