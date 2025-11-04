namespace Uncapped;

public class AlertManager : MonoBehaviour, IInjectGameDependencies
{
	[Header("Alert behavior settings:")]
	[SerializeField]
	[Tooltip("How long (in seconds) to wait until firing another alert IN GENERAL.")]
	private float _alertGlobalCooldownTime; //Field offset: 0x20
	[SerializeField]
	[Tooltip("How long (in seconds) after the first snap-to-alert press can you click again to cycle to the next alert?")]
	private float _alertCycleTimeWindow; //Field offset: 0x24
	[SerializeField]
	[Tooltip("How many alerts to save in our alert cycle?")]
	private uint _alertCycleSize; //Field offset: 0x28
	[CompilerGenerated]
	private Action<Vector3> <OffscreenCombat>k__BackingField; //Field offset: 0x30
	private CameraController _cameraController; //Field offset: 0x38
	private AlertEventCreator _alertEventCreator; //Field offset: 0x40
	private SortedList<Single, AlertContext> _alertList; //Field offset: 0x48
	private float _lastAlertRetrieved; //Field offset: 0x50
	private int _alertIter; //Field offset: 0x54
	private float _lastAlertTimestamp; //Field offset: 0x58
	private int _inGameAnnouncerAlertStatus; //Field offset: 0x5C
	private int _lastAlertingGameFrame; //Field offset: 0x60

	public AlertEventCreator AlertEventCreator
	{
		 get { } //Length: 5
	}

	public Action<Vector3> OffscreenCombat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public AlertManager() { }

	private AlertContext AddNewAlert(AlertContext alert) { }

	public AlertContext AddUnitAlert(AlertContext alert) { }

	public void CleanupAlertList() { }

	public void DisableInGameAnnouncerAlert(int lastGameFrame = -1) { }

	public void EnableInGameAnnouncerAlert() { }

	[Conditional("ENABLE_ALERT_CYCLE_FOCUS")]
	private void FocusAlert() { }

	public AlertEventCreator get_AlertEventCreator() { }

	[CompilerGenerated]
	public Action<Vector3> get_OffscreenCombat() { }

	private AlertContext GetNextAlert() { }

	public bool InGameAnnouncerAlertEnabled(int currentFrame = -1) { }

	public override void Inject(IGameDependenciesProvider deps) { }

	[Conditional("ENABLE_ALERT_CYCLE_FOCUS")]
	private void PanCameraToAlertPosition(Vector3 position) { }

	private void RemoveAlert(int targetIndex) { }

	[CompilerGenerated]
	public void set_OffscreenCombat(Action<Vector3> value) { }

	protected void Update() { }

}

