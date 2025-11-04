namespace Uncapped.UI;

public class LobbyMemberVM : ViewModel<LobbyMember>, IInjectMenuDependencies
{
	[SerializeField]
	private MenuPlayerVM _playerVM; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private DraggableVM <DraggableVM>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private DropTargetVM <DropTargetVM>k__BackingField; //Field offset: 0x68
	private LobbyRole _lobbyRole; //Field offset: 0x70
	private int _roleSlot; //Field offset: 0x74
	private bool _isEmpty; //Field offset: 0x78
	private bool _isHost; //Field offset: 0x79
	private bool _isLocalPlayerHost; //Field offset: 0x7A
	private int _allianceIndex; //Field offset: 0x7C
	private CustomGameLobbyManager _customGameLobbyManager; //Field offset: 0x80

	public private int AllianceIndex
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public bool CanKick
	{
		 get { } //Length: 17
	}

	public bool CanMove
	{
		 get { } //Length: 17
	}

	public bool CanPromote
	{
		 get { } //Length: 17
	}

	public private DraggableVM DraggableVM
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private DropTargetVM DropTargetVM
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool HasContextMenuOptions
	{
		 get { } //Length: 22
	}

	public private bool IsEmpty
	{
		 get { } //Length: 5
		private set { } //Length: 208
	}

	public private bool IsHost
	{
		 get { } //Length: 5
		private set { } //Length: 282
	}

	public private bool IsLocalPlayerHost
	{
		 get { } //Length: 5
		private set { } //Length: 323
	}

	public private LobbyRole LobbyRole
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private int RoleSlot
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public LobbyMemberVM() { }

	public int get_AllianceIndex() { }

	public bool get_CanKick() { }

	public bool get_CanMove() { }

	public bool get_CanPromote() { }

	[CompilerGenerated]
	public DraggableVM get_DraggableVM() { }

	[CompilerGenerated]
	public DropTargetVM get_DropTargetVM() { }

	public bool get_HasContextMenuOptions() { }

	public bool get_IsEmpty() { }

	public bool get_IsHost() { }

	public bool get_IsLocalPlayerHost() { }

	public LobbyRole get_LobbyRole() { }

	public int get_RoleSlot() { }

	public void KickPlayer() { }

	public void PromotePlayer() { }

	protected virtual void RefreshViewModel() { }

	private void set_AllianceIndex(int value) { }

	[CompilerGenerated]
	private void set_DraggableVM(DraggableVM value) { }

	[CompilerGenerated]
	private void set_DropTargetVM(DropTargetVM value) { }

	private void set_IsEmpty(bool value) { }

	private void set_IsHost(bool value) { }

	private void set_IsLocalPlayerHost(bool value) { }

	private void set_LobbyRole(LobbyRole value) { }

	private void set_RoleSlot(int value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

