namespace Uncapped.UI;

public class EditDeckVM : ViewModel<Deck>, IInjectMenuDependencies, IInjectGameDependencies, ICreateHandler
{
	[SerializeField]
	private DeckVM _deckVM; //Field offset: 0x58
	[SerializeField]
	private DragAndDropVM _dragAndDropVM; //Field offset: 0x60
	private IDeckSelector _deckSelector; //Field offset: 0x68
	private IUIObjectPool _pool; //Field offset: 0x70
	private IMenuFlowController _menuFlowController; //Field offset: 0x78
	private SignalRouter _signalRouter; //Field offset: 0x80
	private Cosmetics _cosmetics; //Field offset: 0x88
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x90
	private FeatureToggles _featureToggles; //Field offset: 0x98
	private HDCameraUI _hdUICamera; //Field offset: 0xA0
	private IMenuSceneManager _menuSceneManager; //Field offset: 0xA8
	private CameraController _cameraController; //Field offset: 0xB0
	private UIUnit3DRenderer[] _unit3dRenderers; //Field offset: 0xB8

	public EditDeckVM() { }

	public int FindFirstEmptyAbilitySlot() { }

	public int FindSlotForAbility(AbilityGroup ability) { }

	public RectTransform GetAbilitySlotTransform(int slot) { }

	public RectTransform GetDeckSlotTransform(int index) { }

	public RectTransform GetFirstAbilitySlot() { }

	public virtual void Initialize() { }

	private void InitializeCameraFor3DUnitsIn2DUI() { }

	public int MoveAbilityToEmptySlot(int slotSource) { }

	private void On3dUIChanged(ValueChangedArgs<Boolean> args) { }

	private void OnDeckChanged() { }

	private void OnDragAndDropCompleted(DragPreviewVM dragPreview, DropTargetVM dropTarget) { }

	private void OnSelectUnitDeckSlot(SelectUnitDeckSlotSignal signal) { }

	protected virtual void RefreshViewModel() { }

	public void RegisterDragDropCallbacks(Action<DragPreviewVM> start, Action<DragPreviewVM, DropTargetVM> complete, Action<DragPreviewVM> cancel) { }

	public virtual void Release() { }

	private void ReleaseCameraFor3DUnitsIn2DUI() { }

	private void Render3DUnits() { }

	public bool TryFindFirstAbilitySlot(out RectTransform transform) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

	public void UnregisterDragDropCallbacks(Action<DragPreviewVM> start, Action<DragPreviewVM, DropTargetVM> complete, Action<DragPreviewVM> cancel) { }

	private void UpdateCameraFor3DUnitsIn2DUI() { }

}

