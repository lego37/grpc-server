namespace Uncapped.UI;

public class CustomGameInvitePlayerVM : ViewModel, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public FriendModel friendModel; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal bool <PopulateInvitableFriendsList>b__0(LobbyMember member) { }

	}

	private IUIObjectPool _pool; //Field offset: 0x50
	private FrontServerIntegration _frontServer; //Field offset: 0x58
	private UncappedSteamFriends _steamFriends; //Field offset: 0x60
	private CustomGameLobbyManager _customLobbyManager; //Field offset: 0x68
	private List<CustomGameInvitePlayerItemVM> _inviteItems; //Field offset: 0x70
	[SerializeField]
	private Transform _root; //Field offset: 0x78
	private bool _hasInvitableFriends; //Field offset: 0x80

	public bool HasInvitableFriends
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public CustomGameInvitePlayerVM() { }

	private void ClearInvitableFriendsList() { }

	public bool get_HasInvitableFriends() { }

	public virtual void Initialize() { }

	private void OnFriendsChanged() { }

	private void OnPredictedLobbyChanged() { }

	private void PopulateInvitableFriendsList() { }

	public virtual void Release() { }

	public void set_HasInvitableFriends(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

