namespace Uncapped.UI;

public class CustomGameInvitePlayerItemVM : ViewModel<FriendModel>, IInjectMenuDependencies
{
	internal enum CannotInviteReasonEnum
	{
		None = 0,
		Environment = 1,
		Region = 2,
		InMatch = 3,
		PendingInvite = 4,
		FeatureLocked = 5,
		MissingPartyStatus = 6,
	}

	private bool _canInvite; //Field offset: 0x58
	private CannotInviteReasonEnum _cannotInviteReason; //Field offset: 0x5C
	[SerializeField]
	private FriendVM _friendVM; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private FrontServerIntegration _frontServer; //Field offset: 0x70
	private IGameSettingController _gameSettingsController; //Field offset: 0x78
	private CustomGameLobbyManager _customGameLobbyManager; //Field offset: 0x80

	public bool CanInvite
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public CannotInviteReasonEnum CannotInviteReason
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public CustomGameInvitePlayerItemVM() { }

	public bool get_CanInvite() { }

	public CannotInviteReasonEnum get_CannotInviteReason() { }

	public virtual void Initialize() { }

	public void InviteToGame() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_CanInvite(bool value) { }

	public void set_CannotInviteReason(CannotInviteReasonEnum value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

