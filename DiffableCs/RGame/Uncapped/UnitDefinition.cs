namespace Uncapped;

[CreateAssetMenu(fileName = "UnitDefinition", menuName = "Scriptable Objects/Unit Definition", order = 1)]
public class UnitDefinition : ScriptableObject
{
	public float UnitRadius; //Field offset: 0x18
	public IntKey<UnitType> UnitType; //Field offset: 0x1C
	public int DisplayOrder; //Field offset: 0x20
	[SerializeField]
	private AbilityCastType _castType; //Field offset: 0x24
	[SerializeField]
	private UnitPlacementRules _unitPlacementRules; //Field offset: 0x28
	[SerializeField]
	private ResourceCost _resourceCost; //Field offset: 0x30
	[SerializeField]
	private Prerequisite _prerequisite; //Field offset: 0x38
	[SerializeField]
	private Charges _charges; //Field offset: 0x40
	[SerializeField]
	private DeckSlotFlags _deckSlotFlags; //Field offset: 0x48
	[SerializeField]
	private IntKey<AbilityPresentationElement> _createUnitAbilityVisualAsset; //Field offset: 0x4C
	[SerializeField]
	private IntKey<UnitPreviewElement> _unitPreview; //Field offset: 0x50
	[SerializeField]
	private IntKey<CosmeticItem> _factoryArmyColors; //Field offset: 0x54
	[SerializeField]
	private IntKey<FactionType> _faction; //Field offset: 0x58
	public float PreviewFOVOffset; //Field offset: 0x5C
	[SerializeField]
	private Quaternion _previewGenerationCameraRotation; //Field offset: 0x60
	[SerializeField]
	private AnimationClip _previewPoseClip; //Field offset: 0x70
	public AssetReference PrefabAsset; //Field offset: 0x78
	public float InGamePreviewFOVOffset; //Field offset: 0x80
	public Vector3 Render3DUIPosition; //Field offset: 0x84
	public Vector3 Render3DUIEulerAnglesOffset; //Field offset: 0x90
	public float Render3DUIScale; //Field offset: 0x9C
	[Tooltip("Can this unit be selected, assigned to a control group, etc.")]
	public bool Selectable; //Field offset: 0xA0
	[Tooltip("Can this unit be targeted by abilities")]
	public bool Targetable; //Field offset: 0xA1
	public float SupplyCost; //Field offset: 0xA4
	public bool OverrideGlobalActivationTime; //Field offset: 0xA8
	public float ActivationTime; //Field offset: 0xAC
	public int LeaderPriority; //Field offset: 0xB0
	public UnitRotationConfig UnitRotationConfig; //Field offset: 0xB8
	[SerializeField]
	private float _visionRange; //Field offset: 0xC0
	[FormerlySerializedAs("attributes")]
	[SerializeField]
	private GameAttribute[] _attributes; //Field offset: 0xC8
	public AttackDefinition AttackConfig; //Field offset: 0xD0
	[SerializeField]
	private IntKey<Ability>[] _abilities; //Field offset: 0xD8
	[SerializeField]
	private UnitUpgrade[] _upgrades; //Field offset: 0xE0
	[SerializeField]
	private OutOfCombatUpgrade[] _outOfCombatUpgrades; //Field offset: 0xE8
	[SerializeField]
	private IntKey<EntityLabel>[] _labels; //Field offset: 0xF0
	[SerializeField]
	private IntKey<UnitType>[] _countersOverride; //Field offset: 0xF8
	[SerializeField]
	private IntKey<UnitType>[] _counteredByOverride; //Field offset: 0x100
	[SerializeField]
	private IntKey<UnitType>[] _counterNeutralOverride; //Field offset: 0x108
	[SerializeField]
	private FoWPersistenceType _fowPersistence; //Field offset: 0x110
	public IntKey<EntitySprite> EntityMinimapIcon; //Field offset: 0x114
	public int MinimapIconSize; //Field offset: 0x118
	private LocalizedString _localizedName; //Field offset: 0x120
	private LocalizedString _localizedDesc; //Field offset: 0x128
	private LocalizedString _localizedLore; //Field offset: 0x130
	[Tooltip("Select a string that should override the default display of a unit's type, which is typically, a concatenated string of the domain traits (ex. AIR or GROUND")]
	public LocalizedString OverrideUnitTypeName; //Field offset: 0x138
	public IntKey<Entitlement> EntitlementKey; //Field offset: 0x140
	[SerializeReference]
	public IAIUnitData[] AIDataList; //Field offset: 0x148

	public IntKey<Ability>[] Abilities
	{
		 get { } //Length: 8
	}

	public GameAttribute[] Attributes
	{
		 get { } //Length: 8
	}

	public AbilityCastType CastType
	{
		 get { } //Length: 4
	}

	public Charges Charges
	{
		 get { } //Length: 5
	}

	public IntKey<UnitType>[] CounteredByOverride
	{
		 get { } //Length: 8
	}

	public IntKey<UnitType>[] CounterNeutralOverride
	{
		 get { } //Length: 8
	}

	public IntKey<UnitType>[] CountersOverride
	{
		 get { } //Length: 8
	}

	public IntKey<AbilityPresentationElement> CreateUnitAbilityVisual
	{
		 get { } //Length: 4
	}

	public DeckSlotFlags DeckSlotFlags
	{
		 get { } //Length: 4
	}

	public LocalizedString Description
	{
		 get { } //Length: 519
	}

	public IntKey<FactionType> Faction
	{
		 get { } //Length: 4
	}

	public IntKey<CosmeticItem> FactoryArmyColors
	{
		 get { } //Length: 4
	}

	public FoWPersistenceType FowPersistence
	{
		 get { } //Length: 7
	}

	public bool IsDeckPlayable
	{
		 get { } //Length: 8
	}

	public bool IsReleaseDeckPlayable
	{
		 get { } //Length: 8
	}

	public bool IsUnreleased
	{
		 get { } //Length: 3
	}

	public IntKey<EntityLabel>[] Labels
	{
		 get { } //Length: 8
	}

	public LocalizedString Lore
	{
		 get { } //Length: 519
	}

	public LocalizedString Name
	{
		 get { } //Length: 505
	}

	public OutOfCombatUpgrade[] OutOfCombatUpgrades
	{
		 get { } //Length: 8
	}

	public Prerequisite Prerequisite
	{
		 get { } //Length: 5
	}

	public Quaternion PreviewGenerationCameraRotation
	{
		 get { } //Length: 11
		 set { } //Length: 8
	}

	public AnimationClip PreviewPoseClip
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public Sprite PreviewSprite
	{
		 get { } //Length: 118
	}

	public ResourceCost ResourceCost
	{
		 get { } //Length: 5
	}

	public UnitPlacementRules UnitPlacementRules
	{
		 get { } //Length: 5
	}

	public IntKey<UnitPreviewElement> UnitPreview
	{
		 get { } //Length: 4
	}

	public UnitUpgrade[] Upgrades
	{
		 get { } //Length: 8
	}

	public float VisionRange
	{
		 get { } //Length: 9
	}

	public UnitDefinition() { }

	public string BuildLocalizedKeyForDescription() { }

	public string BuildLocalizedKeyForLore() { }

	public string BuildLocalizedKeyForName() { }

	public IntKey<Ability>[] get_Abilities() { }

	public GameAttribute[] get_Attributes() { }

	public AbilityCastType get_CastType() { }

	public Charges get_Charges() { }

	public IntKey<UnitType>[] get_CounteredByOverride() { }

	public IntKey<UnitType>[] get_CounterNeutralOverride() { }

	public IntKey<UnitType>[] get_CountersOverride() { }

	public IntKey<AbilityPresentationElement> get_CreateUnitAbilityVisual() { }

	public DeckSlotFlags get_DeckSlotFlags() { }

	public LocalizedString get_Description() { }

	public IntKey<FactionType> get_Faction() { }

	public IntKey<CosmeticItem> get_FactoryArmyColors() { }

	public FoWPersistenceType get_FowPersistence() { }

	public bool get_IsDeckPlayable() { }

	public bool get_IsReleaseDeckPlayable() { }

	public bool get_IsUnreleased() { }

	public IntKey<EntityLabel>[] get_Labels() { }

	public LocalizedString get_Lore() { }

	public LocalizedString get_Name() { }

	public OutOfCombatUpgrade[] get_OutOfCombatUpgrades() { }

	public Prerequisite get_Prerequisite() { }

	public Quaternion get_PreviewGenerationCameraRotation() { }

	public AnimationClip get_PreviewPoseClip() { }

	public Sprite get_PreviewSprite() { }

	public ResourceCost get_ResourceCost() { }

	public UnitPlacementRules get_UnitPlacementRules() { }

	public IntKey<UnitPreviewElement> get_UnitPreview() { }

	public UnitUpgrade[] get_Upgrades() { }

	public float get_VisionRange() { }

	private IEnumerable GetCastType() { }

	public bool HasLabel(uint label) { }

	public bool HasLabel(IntKey<EntityLabel> label) { }

	public void set_PreviewGenerationCameraRotation(Quaternion value) { }

	public void set_PreviewPoseClip(AnimationClip value) { }

}

