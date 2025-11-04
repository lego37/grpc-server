namespace Uncapped;

public class PlayerInputHandler : MonoBehaviour, IInjectGameDependencies, ICreateHandler, IDestroyHandler
{
	private CameraController _cameraController; //Field offset: 0x20
	private List<IPlayerInputSubscriber> _externalInputSubscriber; //Field offset: 0x28
	[FormerlySerializedAs("playerActionMap")]
	[SerializeField]
	private InputActionAsset _playerActionMap; //Field offset: 0x30
	private uint _playerActionMapState; //Field offset: 0x38
	private Simulation _simulation; //Field offset: 0x40
	private SignalRouter _signalRouter; //Field offset: 0x48
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x50
	private bool _restoreState; //Field offset: 0x58
	private bool _lockDisabled; //Field offset: 0x59
	private bool _playerInputEnabled; //Field offset: 0x5A
	private SignalInputSubscriber _signalInputSubscriber; //Field offset: 0x60
	public SignalInputAction[] SignalInputActions; //Field offset: 0x68
	public Action<Boolean> OnPlayerInputActionMapToggled; //Field offset: 0x70
	public InputActionReference AssignSelectionToControlGroup1; //Field offset: 0x78
	public InputActionReference AssignSelectionToControlGroup2; //Field offset: 0x80
	public InputActionReference AssignSelectionToControlGroup3; //Field offset: 0x88
	public InputActionReference AssignSelectionToControlGroup4; //Field offset: 0x90
	public InputActionReference AppendSelectionToControlGroup1; //Field offset: 0x98
	public InputActionReference AppendSelectionToControlGroup2; //Field offset: 0xA0
	public InputActionReference AppendSelectionToControlGroup3; //Field offset: 0xA8
	public InputActionReference AppendSelectionToControlGroup4; //Field offset: 0xB0
	public InputActionReference FocusOnHQ; //Field offset: 0xB8
	public InputActionReference FocusControlGroup0; //Field offset: 0xC0
	public InputActionReference FocusControlGroup1; //Field offset: 0xC8
	public InputActionReference FocusControlGroup2; //Field offset: 0xD0
	public InputActionReference FocusControlGroup3; //Field offset: 0xD8
	public InputActionReference FocusControlGroup4; //Field offset: 0xE0
	public InputActionReference CancelActiveAbility; //Field offset: 0xE8
	public InputActionReference QueueCommands; //Field offset: 0xF0
	public InputActionReference ForceSelectAllUnitsOfSameType; //Field offset: 0xF8
	public InputActionReference PlayerPointerPositionInputRef; //Field offset: 0x100
	public InputActionReference PlayerPointerDownInputRef; //Field offset: 0x108
	public InputActionReference PlayerPointerContextDownInputRef; //Field offset: 0x110
	public InputActionReference PingMap; //Field offset: 0x118
	public InputActionReference Spray; //Field offset: 0x120
	public InputActionReference Emote1; //Field offset: 0x128
	public InputActionReference Emote2; //Field offset: 0x130
	public InputActionReference Emote3; //Field offset: 0x138
	public InputActionReference Emote4; //Field offset: 0x140
	public InputActionReference ShowDeckUI; //Field offset: 0x148
	[Tooltip("Input action that drives the camera panning behaviour via up/down/left/right arrow keys")]
	public InputActionReference KeyboardPanAction; //Field offset: 0x150
	[Tooltip("Input action that drives the camera panning behaviour using middle-mouse button dragging")]
	public InputActionReference MousePanAction; //Field offset: 0x158

	public InputActionAsset PlayerActionMap
	{
		 get { } //Length: 5
	}

	public PlayerInputHandler() { }

	public void AddInputSubscriber(IPlayerInputSubscriber sub) { }

	public void ApplyInputActionMask(string actionMapName, InputBinding mask) { }

	public void Disable() { }

	public void DisableInputActionMapByName(string inputMapName) { }

	public void DisableKeyboardHotkeys() { }

	public void EnableInputActionMapByName(string inputMapName) { }

	public void EnableKeyboardHotkeys() { }

	internal void EstablishHotkeyRebindsFromVariableRegister() { }

	public InputActionAsset get_PlayerActionMap() { }

	public bool IsInputActionMapEnabled(string actionMapName) { }

	private void OnActionChange(object actionOrMap, InputActionChange change) { }

	private void OnPlayerCanIssueInputCommands(PlayerCanIssueInputCommandsSignal _) { }

	public void RemoveInputActionMask(string actionMapName) { }

	public void RemoveInputSubscriber(IPlayerInputSubscriber sub) { }

	public void Restore() { }

	private void RestorePlayerActionMapState() { }

	private void SavePlayerActionMapState() { }

	private void SimEvent_GameComplete(object sender, GameCompletedEventArgs _) { }

	private void SimEvent_SimulationShutdown(object sender, SimulationShutdownEventArgs _) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IDestroyHandler.Destroy() { }

}

