namespace Uncapped;

public class UnitPlacementRules
{
	[FormerlySerializedAs("_placementRadius")]
	[SerializeField]
	[Tooltip("Blocking Radius is the radius of the unit being placed if it is static & blocks other units from spawning.")]
	private float _blockingRadius; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Distance from the spawner (or HQ/expansion) a unit can be placed")]
	private FloatInfiniteOption _validPlacementRadius; //Field offset: 0x14
	[SerializeField]
	[Tooltip("Whether or not this unit restricts placement to areas the placing army can see")]
	private bool _placementNeedsVision; //Field offset: 0x1C
	[SerializeField]
	[Tooltip("Whether or not this unit uses building placement rules (locked to grid and unable to overlap worker areas or stationary units)")]
	private bool _useGridLockedPlacementRules; //Field offset: 0x1D
	[SerializeField]
	[Tooltip("Range from which a random angle will be picked to rotate a placeable from it's default orientation")]
	private float _randomRotationRangeDeg; //Field offset: 0x20
	[SerializeField]
	private ConfirmationColor _validColor; //Field offset: 0x24
	[SerializeField]
	private ConfirmationColor _invalidPlacementColor; //Field offset: 0x28
	[SerializeField]
	private ConfirmationColor _insufficientResourcesColor; //Field offset: 0x2C
	[SerializeField]
	private GameObject _previewPrefab; //Field offset: 0x30

	public float BlockingRadius
	{
		 get { } //Length: 6
	}

	public ConfirmationColor InsufficientResourcesColor
	{
		 get { } //Length: 4
	}

	public ConfirmationColor InvalidPlacementColor
	{
		 get { } //Length: 4
	}

	public bool PlacementNeedsVision
	{
		 get { } //Length: 5
	}

	public GameObject PreviewPrefab
	{
		 get { } //Length: 5
	}

	public float RandomRotationRangeDeg
	{
		 get { } //Length: 6
	}

	public bool UseGridLockedPlacementRules
	{
		 get { } //Length: 5
	}

	public ConfirmationColor ValidColor
	{
		 get { } //Length: 4
	}

	public FloatInfiniteOption ValidPlacementRadius
	{
		 get { } //Length: 5
	}

	public UnitPlacementRules() { }

	public float get_BlockingRadius() { }

	public ConfirmationColor get_InsufficientResourcesColor() { }

	public ConfirmationColor get_InvalidPlacementColor() { }

	public bool get_PlacementNeedsVision() { }

	public GameObject get_PreviewPrefab() { }

	public float get_RandomRotationRangeDeg() { }

	public bool get_UseGridLockedPlacementRules() { }

	public ConfirmationColor get_ValidColor() { }

	public FloatInfiniteOption get_ValidPlacementRadius() { }

	public ConfirmationColor GetConfirmationColor(bool isValidPlacement, bool hasEnoughResources) { }

	public void InitializeFromConfig(UnitPlacementRules fromUnitDefinition, EntityConfig entityConfig) { }

}

