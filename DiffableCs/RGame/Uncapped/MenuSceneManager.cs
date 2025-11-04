namespace Uncapped;

public class MenuSceneManager : MonoBehaviour, IMenuSceneManager, IInjectGameDependencies, IInjectMenuDependencies, IInitializeHandler, IReleaseHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public MenuSceneManager <>4__this; //Field offset: 0x10
		public SceneInstance sceneInstance; //Field offset: 0x18

		public <>c__DisplayClass39_0() { }

		internal void <ActivateCockpitScene>b__0(AsyncOperation _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public MenuSceneManager <>4__this; //Field offset: 0x10
		public UnitPreviewParameters loadParams; //Field offset: 0x18

		public <>c__DisplayClass48_0() { }

		internal void <LoadUnitAndCosmetics>b__0() { }

	}

	internal struct UnitPreviewInstance
	{
		[CompilerGenerated]
		private readonly int <RenderContextId>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly UnitPreviewParameters <PreviewParams>k__BackingField; //Field offset: 0x8

		public UnitPreviewParameters PreviewParams
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 19
		}

		public int RenderContextId
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 3
		}

		public UnitPreviewInstance(int renderContextId, UnitPreviewParameters previewParams) { }

		[CompilerGenerated]
		[IsReadOnly]
		public UnitPreviewParameters get_PreviewParams() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_RenderContextId() { }

	}

	[SerializeField]
	private GameSceneSO _unitPreviewSceneAsset; //Field offset: 0x20
	[SerializeField]
	private GameSceneSO _cockpitSceneAsset; //Field offset: 0x28
	[SerializeField]
	private GameObject _menuSceneLighting; //Field offset: 0x30
	private AsyncOperation _activateCockpitScene; //Field offset: 0x38
	private CockpitScene _cockpitScene; //Field offset: 0x40
	private bool _shouldShowCockpit; //Field offset: 0x48
	private AsyncOperationHandle<SceneInstance> _loadPreviewSceneHandle; //Field offset: 0x50
	private UnitPreviewScene _unitPreviewScene; //Field offset: 0x70
	private UnitPreviewInstance _activePreviewInstance; //Field offset: 0x78
	private List<UnitPreviewInstance> _previewInstances; //Field offset: 0xA0
	private IGameDependenciesProvider _gameDeps; //Field offset: 0xA8
	private IMenuDependenciesProvider _menuDeps; //Field offset: 0xB0
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xB8
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0xC0
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0xC8
	private FeatureToggles _featureToggles; //Field offset: 0xD0
	private Simulation _simulation; //Field offset: 0xD8
	private MapManager _mapManager; //Field offset: 0xE0
	private CoroutineHandle _processUpdateHandle; //Field offset: 0xE8
	[CompilerGenerated]
	private Action <CockpitActivated>k__BackingField; //Field offset: 0xF0

	public override Action CockpitActivated
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override bool IsCockpitLoaded
	{
		 get { } //Length: 202
	}

	public MenuSceneManager() { }

	private void ActivateCockpitScene(SceneInstance sceneInstance) { }

	public override void EnableMenuSceneLighting(bool enable) { }

	[CompilerGenerated]
	public override Action get_CockpitActivated() { }

	public override bool get_IsCockpitLoaded() { }

	private T GetRootComponentFromScene(Scene scene) { }

	public override IUIRoot GetWorldUIRoot(CanvasType canvas) { }

	public override void HandleReset(ResetMode _) { }

	public override void HideAllPreviews() { }

	private void HideCockpitScene() { }

	public override void HidePreview(object context) { }

	private void LoadPreviewContent() { }

	private void LoadPreviewScene() { }

	private void LoadUnitAndCosmetics() { }

	private void On3dUIEnabledChanged(ValueChangedArgs<Boolean> args) { }

	private void OnLoadCockpitSceneComplete(AsyncOperationHandle<SceneInstance> sceneHandle) { }

	private void OnLoadMapStarted(AssetReference _) { }

	private void OnLoadPreviewSceneComplete(AsyncOperationHandle<SceneInstance> scene) { }

	private void OnLoginSuccess() { }

	public override void RotatePreview(float rotateDegrees) { }

	[CompilerGenerated]
	public override void set_CockpitActivated(Action value) { }

	private void ShowCockpitScene() { }

	public override void ShowPreview(object context, UnitPreviewParameters previewParams) { }

	private bool TryGetPreviewInstanceIndex(int renderContextId, out int index) { }

	private void TryHideCockpitScene() { }

	public override void TryShowCockpitScene() { }

	private void TryShowContent() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

