namespace Uncapped.UI;

public class PingButtonVM : ViewModel, IInjectGameDependencies
{
	private bool _isCastable; //Field offset: 0x50
	private bool _isOnCooldown; //Field offset: 0x51
	private bool _isInteractable; //Field offset: 0x52
	private LocalizedString _name; //Field offset: 0x58
	private Sprite _icon; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	private IntKey<PingType> _pingType; //Field offset: 0x68
	private SignalRouter _signalRouter; //Field offset: 0x70
	private Simulation _simulation; //Field offset: 0x78

	public private Sprite Icon
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	[Tooltip("Specific data configured condition for pings (ex. can't use expansion ping when all expansions are built)")]
	public private bool IsCastable
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool IsInteractable
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool IsOnCooldown
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private LocalizedString Name
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public private IntKey<PingType> PingType
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public PingButtonVM() { }

	public void DisableInteractability() { }

	public Sprite get_Icon() { }

	public bool get_IsCastable() { }

	public bool get_IsInteractable() { }

	public bool get_IsOnCooldown() { }

	public LocalizedString get_Name() { }

	public IntKey<PingType> get_PingType() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	private void set_Icon(Sprite value) { }

	private void set_IsCastable(bool value) { }

	private void set_IsInteractable(bool value) { }

	private void set_IsOnCooldown(bool value) { }

	private void set_Name(LocalizedString value) { }

	private void set_PingType(IntKey<PingType> value) { }

	public void StartPerformPing() { }

	internal void UpdateDisplay() { }

	public void UpdateInteractability() { }

}

