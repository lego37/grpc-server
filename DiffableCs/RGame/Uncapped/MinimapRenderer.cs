namespace Uncapped;

[RequireComponent(typeof(RawImage))]
[RequireComponent(typeof(RectTransform))]
public class MinimapRenderer : MonoBehaviour, IInjectGameDependencies, ICreateHandler, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass81_0
	{
		public PoolObject<GameObject> ping; //Field offset: 0x10

		public <>c__DisplayClass81_0() { }

		internal void <DrawPing>b__0() { }

	}

	private const int ComputeDrawnSpriteIndex = 0; //Field offset: 0x0
	private static readonly int FOWImageId; //Field offset: 0x0
	[SerializeField]
	private EntitySpriteTable _entitySpriteTable; //Field offset: 0x20
	private EntitySprite[] _loadedEntityMinimapSprites; //Field offset: 0x28
	private int _missingEntitySpriteIndex; //Field offset: 0x30
	private Dictionary<UInt32, Int32> _unitArmyToEntitySpriteIndexMap; //Field offset: 0x38
	private SparseDataSet<MinimapFootprint> _inUseFootprints; //Field offset: 0x40
	private List<UInt32> _onHitFootprints; //Field offset: 0x48
	[SerializeField]
	private AlertPrefabsConfig _alertPerfabsConfig; //Field offset: 0x50
	private MinimapManager _minimapManager; //Field offset: 0x58
	private Map _currentMap; //Field offset: 0x60
	private Simulation _simulation; //Field offset: 0x68
	private IGameObjectPool _gameObjectPool; //Field offset: 0x70
	private MinimapElementPool _miniMapPool; //Field offset: 0x78
	private FogOfWarManager _fogOfWarManager; //Field offset: 0x80
	private ArmyColorsManager _armyColorsManager; //Field offset: 0x88
	[SerializeField]
	private RawImage _backgroundImage; //Field offset: 0x90
	[SerializeField]
	private RawImage _mapImage; //Field offset: 0x98
	[SerializeField]
	private RawImage _fogOfWarImage; //Field offset: 0xA0
	[SerializeField]
	private RawImage _hoverOverlay; //Field offset: 0xA8
	private RectTransform _rectTransform; //Field offset: 0xB0
	private List<UInt32> _elementsToRemove; //Field offset: 0xB8
	private List<MinimapElementComponent> _updatedElements; //Field offset: 0xC0
	private SortedList<UInt32, List`1<MinimapElementComponent>> _zLayerDrawBuffer; //Field offset: 0xC8
	[SerializeField]
	private ComputeShader _minimapShader; //Field offset: 0xD0
	[SerializeField]
	private RawImage _selectedUnitPlane; //Field offset: 0xD8
	private MinimapComputeLayer _selectedUnitLayer; //Field offset: 0xE0
	[SerializeField]
	private RawImage _unselectedUnitPlane; //Field offset: 0xE8
	private MinimapComputeLayer _unselectedUnitLayer; //Field offset: 0xF0
	[CompilerGenerated]
	private float <GameToMinimapWidth>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private float <GameToMinimapHeight>k__BackingField; //Field offset: 0xFC
	[CompilerGenerated]
	private float <MinimapToGameWidth>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private float <MinimapToGameHeight>k__BackingField; //Field offset: 0x104
	private bool _noDragUntilNextLeftClick; //Field offset: 0x108

	public AlertPrefabsConfig AlertPrefabsConfig
	{
		 get { } //Length: 5
	}

	private float ElementDepthScale
	{
		private get { } //Length: 36
	}

	private float ElementWidthScale
	{
		private get { } //Length: 36
	}

	public EntitySpriteTable EntitySpriteTable
	{
		 get { } //Length: 5
	}

	public private float GameToMinimapHeight
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float GameToMinimapWidth
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float MinimapToGameHeight
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float MinimapToGameWidth
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	private static MinimapRenderer() { }

	public MinimapRenderer() { }

	private bool AttemptActivateAbility(PointerEventData eventData) { }

	private void DispatchComputeRendering() { }

	public void DrawPing(AlertType alertType, Vector3 worldPosition) { }

	private MinimapFootprint GenerateUnitFootprint(Unit unit) { }

	public AlertPrefabsConfig get_AlertPrefabsConfig() { }

	private float get_ElementDepthScale() { }

	private float get_ElementWidthScale() { }

	public EntitySpriteTable get_EntitySpriteTable() { }

	[CompilerGenerated]
	public float get_GameToMinimapHeight() { }

	[CompilerGenerated]
	public float get_GameToMinimapWidth() { }

	[CompilerGenerated]
	public float get_MinimapToGameHeight() { }

	[CompilerGenerated]
	public float get_MinimapToGameWidth() { }

	private MinimapElementComponent GetAvailableMinimapElement(uint entityId, int spriteIndex, string name, int size) { }

	public PoolObject<GameObject> GetAvailableMinimapObject(GameObject prefab, Vector3 worldPosition) { }

	private EntitySprite GetEntitySpriteFromIndex(int index) { }

	private Color GetFootprintColor(MinimapFootprint footprint) { }

	private MinimapElementComponent GetMinimapElementFromEntitySpriteTable(uint entityId, EntityConfig entityConfig) { }

	private Vector2 GetMinimapPositionFromPointer(PointerEventData eventData) { }

	private int GetOrSetUnitToSpriteVariation(EntityConfig entityConfig) { }

	public AlertPrefab GetPrefabFromAlertType(AlertType alertType, AlertPrefabsConfig alertConfig) { }

	private bool IsUIDrawn(Unit unit) { }

	private void MoveCamera(PointerEventData eventData) { }

	protected void OnDestroy() { }

	private void OnDisplayDependenciesCreated(InGameUICreatedSignal signal) { }

	private void ProcessRightClickCommands(PointerEventData eventData) { }

	public void ProcessUnits() { }

	private void ReclaimPingObject(ref PoolObject<GameObject>& ping) { }

	public void RegisterNewUnits(IReadOnlyUnitSet newUnits, UnitSelectionSet selectedUnits) { }

	public void ReleaseUnits(IReadOnlyUnitSet releasedUnits) { }

	public void ResetFootprints() { }

	public void ResetRenderer() { }

	public void SendElementsToBack(SortedList<UInt32, List`1<MinimapElementComponent>> zLayerDrawBuffer) { }

	public void SendElementsToFront(List<MinimapElementComponent> elements) { }

	[CompilerGenerated]
	private void set_GameToMinimapHeight(float value) { }

	[CompilerGenerated]
	private void set_GameToMinimapWidth(float value) { }

	[CompilerGenerated]
	private void set_MinimapToGameHeight(float value) { }

	[CompilerGenerated]
	private void set_MinimapToGameWidth(float value) { }

	public void SetupMap(Map map) { }

	public void TriggerOnHitAnimation(uint entityId, int blinks, float blinkDuration) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	public void UnitSelectionChanged(HashSet<UInt32> previousSelection, IReadOnlyUnitSelectionSet currentSelection) { }

	private override void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(PointerEventData eventData) { }

	public void UpdateHoverState(bool isMouseOverMinimap) { }

	private void UpdateMappedUIElement(MinimapElementComponent element, Vector2 minimapLocation, bool isSelected, SortedList<UInt32, List`1<MinimapElementComponent>> zLayerDrawBuffer, List<MinimapElementComponent> selectedElements) { }

	private void UpdateMinimapBlink() { }

	private void UpdateUIIconColor() { }

	public void UpdateUnitFootprints() { }

}

