namespace Uncapped.FogOfWar;

public class FogOfWarManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__60 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public FogOfWarManager <>4__this; //Field offset: 0x18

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
		public <ProcessUpdate>d__60(int <>1__state) { }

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

	private struct FoWUnitData
	{
		public float VisionRange; //Field offset: 0x0

	}

	private const byte ClearColor = 255; //Field offset: 0x0
	private static readonly int MinimapFogColorId; //Field offset: 0x0
	private PresentationComponentBuffers _presentationComponentBuffers; //Field offset: 0x20
	private Simulation _simulation; //Field offset: 0x28
	private UnitManager _unitManager; //Field offset: 0x30
	private StaticGameData _staticGameData; //Field offset: 0x38
	private MapManager _mapManager; //Field offset: 0x40
	private MapInfo _mapInfo; //Field offset: 0x48
	[SerializeField]
	private ComputeShader _visibilityComputeShader; //Field offset: 0x68
	private VisibilityRendererCompute _renderer; //Field offset: 0x70
	[SerializeField]
	private int _blurAmount; //Field offset: 0x78
	[SerializeField]
	private int _blurIterations; //Field offset: 0x7C
	[SerializeField]
	private BlurType _blurType; //Field offset: 0x80
	private Blur _blur; //Field offset: 0x88
	private CoroutineHandle _updateDrawingHandle; //Field offset: 0x90
	private FogOfWarOverlayPass _overlayFog; //Field offset: 0x98
	private VolumetricFogOfWar _volumetricFog; //Field offset: 0xA0
	private bool _useOverlayFog; //Field offset: 0xA8
	private bool _useVolumetricFog; //Field offset: 0xA9
	[CompilerGenerated]
	private RenderTexture <VisibilityTexture>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Texture <VisibilityTextureBlurred>k__BackingField; //Field offset: 0xB8
	public RenderTexture MinimapFogOfWarTexture; //Field offset: 0xC0
	[SerializeField]
	private Material _minimapFogOfWarRenderer; //Field offset: 0xC8
	public Color32 MinimapFogColor; //Field offset: 0xD0
	public Material VisualPassMaterial; //Field offset: 0xD8
	[SerializeField]
	private Material _blurMaterial; //Field offset: 0xE0
	private bool _persistEnemyCount; //Field offset: 0xE8
	private bool _clearEnemyCountNextFrame; //Field offset: 0xE9
	private ComponentBuffer<FoWUnitData> _trackedUnits; //Field offset: 0xF0

	public MapInfo MapInfo
	{
		 get { } //Length: 19
	}

	public bool UseOverlayFog
	{
		 get { } //Length: 8
		 set { } //Length: 242
	}

	public bool UseVolumetricFog
	{
		 get { } //Length: 8
		 set { } //Length: 306
	}

	public private RenderTexture VisibilityTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private Texture VisibilityTextureBlurred
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private static FogOfWarManager() { }

	public FogOfWarManager() { }

	private void CaptureEnemyUnitData(Vector3 position, Nullable<Vector3> velocity) { }

	private void CaptureFriendlyUnitData(Vector3 position, float visionRange) { }

	private void CompileFogOfWarMinimapTexture() { }

	private void CompileVisibilityTextures() { }

	public MapInfo get_MapInfo() { }

	public bool get_UseOverlayFog() { }

	public bool get_UseVolumetricFog() { }

	[CompilerGenerated]
	public RenderTexture get_VisibilityTexture() { }

	[CompilerGenerated]
	public Texture get_VisibilityTextureBlurred() { }

	private FogOfWarOverlayPass GetRenderer(Volume postProcessingVolume) { }

	public void Init(Simulation simulation, UnitManager unitManager, MapManager mapManager, SignalRouter signalRouter, PresentationComponentBuffers presentationComponentBuffers) { }

	private void MapManager_OnLoadMap(MapLoadedSignal signal) { }

	protected void OnDestroy() { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__60))]
	private IEnumerator<Single> ProcessUpdate() { }

	private void RefreshMode(RefreshFogOfWarModeSignal signal) { }

	private void RenderVisibilityMask() { }

	internal void ResetTrackedUnits() { }

	public void set_UseOverlayFog(bool value) { }

	public void set_UseVolumetricFog(bool value) { }

	[CompilerGenerated]
	private void set_VisibilityTexture(RenderTexture value) { }

	[CompilerGenerated]
	private void set_VisibilityTextureBlurred(Texture value) { }

	public void SetupGraphicsResources(MapInfo mapInfo) { }

	private bool ShouldUseOverlay(FogOfWarQuality quality) { }

	private bool ShouldUseVolumetric(FogOfWarQuality quality) { }

	private void SimEvent_GameCompleted(object sender, GameCompletedEventArgs args) { }

	private void SimEvent_GameCreated(object sender, GameCreatedEventArgs args) { }

	private void SimEvent_SimulationShutdown(object sender, SimulationShutdownEventArgs args) { }

	private void TrackUnits(IReadOnlyUnitSet units, IReadOnlySimFrameComponentBuffers frame, uint localAllianceId) { }

	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs args) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs args) { }

}

