namespace Uncapped;

public class BalanceOfPowerUIController : UIObject, IInjectGameDependencies
{
	[SerializeField]
	private TMP_Text _standardGameplayGameClock; //Field offset: 0x38
	[SerializeField]
	private TMP_Text _balanceOfPowerGameClock; //Field offset: 0x40
	[SerializeField]
	private TMP_Text _nameTeamOne; //Field offset: 0x48
	[SerializeField]
	private TMP_Text _nameTeamTwo; //Field offset: 0x50
	[SerializeField]
	private TMP_Text _percentTeamOne; //Field offset: 0x58
	[SerializeField]
	private TMP_Text _percentTeamTwo; //Field offset: 0x60
	[SerializeField]
	private Slider _sliderBalanceOfPower; //Field offset: 0x68
	[SerializeField]
	private GameObject _uiBalanceOfPowerElements; //Field offset: 0x70
	[SerializeField]
	private GameObject _uiSharedElements; //Field offset: 0x78
	[SerializeField]
	private GameObject _uiStandardGameplayElements; //Field offset: 0x80
	[SerializeField]
	[Tooltip("How many seconds from the end of sudden death should the UI flashing behavior kick into gear?")]
	private float _balanceOfPowerFinalSecondsDuration; //Field offset: 0x88
	[SerializeField]
	[Tooltip("The clock that appears (flashes) in the final few seconds before sudden death ends")]
	private TMP_Text _finalSecondsGameClock; //Field offset: 0x90
	[SerializeField]
	private GameObject _finalSecondsGameClockElement; //Field offset: 0x98
	[SerializeField]
	private RectTransform _finalSecondsSliderFillRect; //Field offset: 0xA0
	[SerializeField]
	private RectTransform _finalSecondsSliderBackgroundRect; //Field offset: 0xA8
	private Simulation _simulation; //Field offset: 0xB0

	public BalanceOfPowerUIController() { }

	protected static int GetBalanceOfPowerRoundedResult(float balanceOfPower) { }

	public virtual void Initialize() { }

	public virtual void Release() { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

}

