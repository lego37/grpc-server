namespace Uncapped;

public class CameraController : MonoBehaviour, IPlayerInputSubscriber, ICameraServiceProvider, IController<AudioListenerControlContext>, IController<UICameraTargetControlContext>, IInjectGameDependencies, IInjectMenuDependencies, ICreateHandler
{
	private class AutoPanState : FSMState<CameraController>
	{
		private Vector3 _autoPanCurrentVelocity; //Field offset: 0x20
		private Vector3 _autoPanCurrentFinalDestination; //Field offset: 0x2C

		public AutoPanState() { }

		public virtual void TransitionIn() { }

		public virtual FSMStatus Update() { }

	}

	private class DefaultPanState : FSMState<CameraController>
	{
		internal struct GUITHREADINFO
		{
			public int Size; //Field offset: 0x0
			public int Flags; //Field offset: 0x4
			public IntPtr HwndActive; //Field offset: 0x8
			public IntPtr HwndFocus; //Field offset: 0x10
			public IntPtr HwndCapture; //Field offset: 0x18
			public IntPtr HwndMenuOwner; //Field offset: 0x20
			public IntPtr HwndMoveSize; //Field offset: 0x28
			public IntPtr HwndCaret; //Field offset: 0x30
			public RECT RectCaret; //Field offset: 0x38

		}

		internal struct RECT
		{
			public int Left; //Field offset: 0x0
			public int Top; //Field offset: 0x4
			public int Right; //Field offset: 0x8
			public int Bottom; //Field offset: 0xC

		}

		private IntPtr _mainWindowHandle; //Field offset: 0x20
		private IntPtr _windowThreadProcessId; //Field offset: 0x28

		public DefaultPanState() { }

		[CompilerGenerated]
		private void <ConfineCursorToCameraRect>g__FullScreenConstrain|13_0() { }

		[CompilerGenerated]
		private void <ConfineCursorToCameraRect>g__WindowedScreenConstrain|13_1() { }

		[DefaultDllImportSearchPaths(DllImportSearchPath::UserDirectories (1024))]
		public static bool ClipCursor(ref RECT rect) { }

		[DefaultDllImportSearchPaths(DllImportSearchPath::UserDirectories (1024))]
		public static bool ClipCursor(IntPtr rectPtr) { }

		private void ConfineCursorToCameraRect() { }

		[DefaultDllImportSearchPaths(DllImportSearchPath::UserDirectories (1024))]
		private static IntPtr FindWindow(string lpClassName, string lpWindowName) { }

		[DefaultDllImportSearchPaths(DllImportSearchPath::UserDirectories (1024))]
		public static bool GetGUIThreadInfo(IntPtr threadPtr, ref GUITHREADINFO lpgui) { }

		[DefaultDllImportSearchPaths(DllImportSearchPath::UserDirectories (1024))]
		private static bool GetWindowRect(IntPtr hWnd, out RECT lpRect) { }

		[DefaultDllImportSearchPaths(DllImportSearchPath::UserDirectories (1024))]
		public static IntPtr GetWindowThreadProcessId(IntPtr hWnd, out uint processId) { }

		private bool IsWindowBeingMovedOrResized() { }

		public void RefreshMainWindowHandle() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class MiddleMousePanState : FSMState<CameraController>
	{
		private Vector2 _startDragMousePos; //Field offset: 0x20

		public MiddleMousePanState() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	public Camera Camera; //Field offset: 0x20
	private AudioListenerControlContext _listenerContext; //Field offset: 0x28
	private UICameraTargetControlContext _uiCameraTargetControlContext; //Field offset: 0x30
	[Tooltip("How many pixels from the edge of the screen does the mouse cursor need to be in order for the camera to pan")]
	public float DistanceFromEdgeForPan; //Field offset: 0x38
	[Tooltip("How many meters/second exactly does the camera pan when using arrow keys/screen-edge panning.")]
	public float CameraPanSpeedPerSecond; //Field offset: 0x3C
	[Tooltip("Mouse-pan speed relative to the distance of the screen dragged each frame during a pan action. (only approximate values, unity docs don't provide a clear definition of what the mouse pan values represent)")]
	public float MouseCameraPanSpeedPerSecond; //Field offset: 0x40
	public Ease PanTeleportEase; //Field offset: 0x44
	[Tooltip("How long does it keep the directional input around, to allow diagonal teleport")]
	public float TapTeleportDirectionTimeout; //Field offset: 0x48
	private Vector2 _panFactor; //Field offset: 0x4C
	[FormerlySerializedAs("autoPanDuration")]
	[Range(0.1, 2)]
	[SerializeField]
	[Tooltip("Approximately the time it will for the camera to reach the target when auto focusing. A smaller value will reach the target faster.")]
	private float _autoPanDuration; //Field offset: 0x54
	[Range(0, 2)]
	[SerializeField]
	[Tooltip("The max distance from the target at which an auto-pan stops")]
	private float _autoPanDestinationThreshold; //Field offset: 0x58
	[Range(0, 2)]
	[SerializeField]
	[Tooltip("The max velocity at which an auto-pan can be interrupted by keyboard/mouse panning")]
	private float _autoPanMaxInterruptVelocity; //Field offset: 0x5C
	[SerializeField]
	private CustomPassVolume _customPassVolume; //Field offset: 0x60
	[SerializeField]
	private int _healthbarCustomPass; //Field offset: 0x68
	[SerializeField]
	private int _spawnWorkerProgressBarPassIndex; //Field offset: 0x6C
	[SerializeField]
	private int _activationProgressBarPassIndex; //Field offset: 0x70
	[SerializeField]
	private int _techProgressBarPassIndex; //Field offset: 0x74
	private bool _isMousePanning; //Field offset: 0x78
	private bool _allowUserCameraMovement; //Field offset: 0x79
	private bool _is3DUIPassVisible; //Field offset: 0x7A
	private Vector2 _mouseEdgePanFactor; //Field offset: 0x7C
	private Vector3 _autoPanFinalDestination; //Field offset: 0x84
	private bool _isAutoPanning; //Field offset: 0x90
	private MapManager _mapManager; //Field offset: 0x98
	private FSM<CameraController> _fsm; //Field offset: 0xA0
	private ICameraControllerModifier _cameraModifier; //Field offset: 0xA8
	private Simulation _simulation; //Field offset: 0xB0
	private UnitManager _unitManager; //Field offset: 0xB8
	private AudioListenerControllable _audioListenerControllable; //Field offset: 0xC0
	private UICameraTargetControllable _uiCameraTargetControllable; //Field offset: 0xC8
	private ScreenManager _screenManager; //Field offset: 0xD0
	private Tween _cameraTweenHandle; //Field offset: 0xD8
	private UnitSelector _unitSelector; //Field offset: 0xE0
	private SignalRouter _signalRouter; //Field offset: 0xE8
	private ServiceManager _serviceManager; //Field offset: 0xF0
	private InputAction _keyboardPanAction; //Field offset: 0xF8
	private InputAction _mousePanAction; //Field offset: 0x100
	private DefaultPanState _defaultPanState; //Field offset: 0x108
	private MiddleMousePanState _mousePanState; //Field offset: 0x110
	private AutoPanState _autoPanState; //Field offset: 0x118

	public ProgressBarCustomPass ActivationProgressBarPass
	{
		 get { } //Length: 199
	}

	public Transform CameraTarget
	{
		 get { } //Length: 162
	}

	public bool CanUserMoveCamera
	{
		 get { } //Length: 121
	}

	public ProgressBarCustomPass HealthbarBarPass
	{
		 get { } //Length: 199
	}

	public bool Is3DUIPassVisible
	{
		 get { } //Length: 5
	}

	public bool IsAutoPanning
	{
		 get { } //Length: 8
	}

	public bool IsMousePanning
	{
		 get { } //Length: 5
	}

	public bool PanningDown
	{
		 get { } //Length: 14
	}

	public bool PanningLeft
	{
		 get { } //Length: 11
	}

	public bool PanningRight
	{
		 get { } //Length: 15
	}

	public bool PanningUp
	{
		 get { } //Length: 18
	}

	public ProgressBarCustomPass SpawnWorkerProgressBarPass
	{
		 get { } //Length: 199
	}

	public ProgressBarCustomPass TechProgressBarPass
	{
		 get { } //Length: 199
	}

	private override AudioListenerControlContext Uncapped.IController<Uncapped.AudioListenerControlContext>.Context
	{
		private get { } //Length: 5
	}

	private override UICameraTargetControlContext Uncapped.IController<Uncapped.UICameraTargetControlContext>.Context
	{
		private get { } //Length: 5
	}

	public CameraController() { }

	private void AttachLightRig() { }

	public void AutoPanToPosition(Vector3 destination) { }

	public void AutoPanToUnit(Unit unit) { }

	private Vector3 CalculateCameraPosition(Vector3 position) { }

	private Vector3 CalculateCameraPositionFromUnit(Unit unit) { }

	public void CancelCameraTween() { }

	private Vector3 ClampToMap(Vector3 position) { }

	public void FocusOnPosition(Vector3 position) { }

	public void FocusOnUnit(Unit unit) { }

	public ProgressBarCustomPass get_ActivationProgressBarPass() { }

	public Transform get_CameraTarget() { }

	public bool get_CanUserMoveCamera() { }

	public ProgressBarCustomPass get_HealthbarBarPass() { }

	public bool get_Is3DUIPassVisible() { }

	public bool get_IsAutoPanning() { }

	public bool get_IsMousePanning() { }

	public bool get_PanningDown() { }

	public bool get_PanningLeft() { }

	public bool get_PanningRight() { }

	public bool get_PanningUp() { }

	public ProgressBarCustomPass get_SpawnWorkerProgressBarPass() { }

	public ProgressBarCustomPass get_TechProgressBarPass() { }

	private void MousePanActionEnded(CallbackContext context) { }

	private void MousePanActionStarted(CallbackContext context) { }

	protected void OnApplicationFocus(bool focus) { }

	private void OnCountdownFinished(CountdownFinishedSignal signal) { }

	protected void OnDrawGizmosSelected() { }

	private void OnGamePresentationStarted() { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	private void OnPlayerInputActionMapToggled(bool enabled) { }

	private void OnSimulationShutdown(object sender, SimulationShutdownEventArgs e) { }

	private void PanCamera(Vector2 panFactor, float speed) { }

	public void PanTweenCamera(Vector2 panFactor, float distance) { }

	public void PlayerViewCameraCut(Vector3 newLocation) { }

	public void PlayerViewCameraTween(Vector3 newLocation, float tweenTime) { }

	public void ProcessUpdate() { }

	public void ReleasePlayerControl() { }

	private void ScreenManager_FullScreenModeChanged(object sender, FullScreenMode e) { }

	private void ScreenManager_ScreenSizeModeChanged(object sender, Vector2Int e) { }

	public void Set3DUIPassVisibility(bool visible) { }

	private void SimEvent_GameCompleted(object sender, GameCompletedEventArgs _) { }

	private void Simulation_GameCreated(object sender, GameCreatedEventArgs _) { }

	private void StartAutoPanning(Vector3 destination) { }

	public void StopAutoPanning() { }

	private override void Uncapped.ICameraServiceProvider.StartToShake(float duration, float amount, float decreaseFactor) { }

	private override AudioListenerControlContext Uncapped.IController<Uncapped.AudioListenerControlContext>.get_Context() { }

	private override void Uncapped.IController<Uncapped.UICameraTargetControlContext>.GainControl() { }

	private override UICameraTargetControlContext Uncapped.IController<Uncapped.UICameraTargetControlContext>.get_Context() { }

	private override void Uncapped.IController<Uncapped.UICameraTargetControlContext>.LoseControl() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.IPlayerInputSubscriber.SubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	private override void Uncapped.IPlayerInputSubscriber.UnsubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UnitManager_FocusLocalPlayerHQ(object sender, UnitEventArgs e) { }

	private void UnitManager_UnitsDying(object sender, UnitEventArgs e) { }

}

