namespace Uncapped;

public class MinimapManager : MonoBehaviour, IInjectGameDependencies, IInitializeHandler, IReleaseHandler
{
	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__25 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public MinimapManager <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <ProcessUpdate>d__25(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private MinimapRenderer _minimapRenderer; //Field offset: 0x20
	[SerializeField]
	private CameraFrustumRenderer _cameraFrustumRenderer; //Field offset: 0x28
	private CameraController _cameraController; //Field offset: 0x30
	private UnitManager _unitManager; //Field offset: 0x38
	private Simulation _simulation; //Field offset: 0x40
	private UnitSelector _unitSelector; //Field offset: 0x48
	private MapManager _mapManager; //Field offset: 0x50
	private SignalRouter _signalRouter; //Field offset: 0x58
	private PlayerInputHandler _playerInputHandler; //Field offset: 0x60
	private CoroutineHandle _updateDrawingHandle; //Field offset: 0x68
	private Vector2[] _frustumCorners; //Field offset: 0x70
	private bool _playerInputEnabled; //Field offset: 0x78
	[SerializeField]
	[Tooltip("How many blinks to process per OnHit occurrence")]
	private int _onHitBlinks; //Field offset: 0x7C
	[SerializeField]
	[Tooltip("How long each blink should last during OnHit animation.")]
	private float _onHitBlinkDuration; //Field offset: 0x80

	public CameraFrustumRenderer CameraFrustumRenderer
	{
		 get { } //Length: 5
	}

	public bool PlayerInputEnabled
	{
		 get { } //Length: 5
	}

	public MinimapManager() { }

	private Vector2 ConvertFrustumRayHit(Vector2 point) { }

	private void CreatePing(AlertPingSignal signal) { }

	private float GameToMinimapHeight() { }

	public float GameToMinimapWidth() { }

	public CameraFrustumRenderer get_CameraFrustumRenderer() { }

	public bool get_PlayerInputEnabled() { }

	public PoolObject<GameObject> GetAvailableMinimapObject(GameObject show, Vector3 worldpos) { }

	public void HandleEntityHit(HitByEventData entityHitByEvent) { }

	internal void HandleReset(ResetMode _) { }

	private void InitFrustrum() { }

	public void MinimapMoveCamera(Vector2 position) { }

	private float MinimapToGameHeight() { }

	private float MinimapToGameWidth() { }

	private void OnPerspectiveArmyColorsChanged(PerspectiveArmyColorsChangedSignal signal) { }

	private void OnPlayerInputActionMapToggled(bool enabled) { }

	private void OnUnitsInitialized(object sender, UnitEventArgs args) { }

	private void OnUnitsReleased(object sender, UnitEventArgs args) { }

	public void ProcessMinimapRightClick(Vector3 location) { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__25))]
	protected IEnumerator<Single> ProcessUpdate() { }

	private void SelectionChanged(object sender, SelectionChangedArgs args) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private void StartRendering() { }

	public bool TryActivateUnitAbility(Vector3 location) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private void UpdateCameraFrustum() { }

}

