namespace Uncapped;

public class GameFilters
{
	[SerializeField]
	private IntKey<PresentationLabel> _engagedLabel; //Field offset: 0x10
	[SerializeField]
	private LabelFilter _cloakedFilter; //Field offset: 0x18
	[SerializeField]
	private LabelFilter _detectorFilter; //Field offset: 0x20
	[SerializeField]
	private LabelFilter _immobileFilter; //Field offset: 0x28
	[SerializeField]
	private LabelFilter _deployedFilter; //Field offset: 0x30
	[SerializeField]
	private LabelFilter _flyingFilter; //Field offset: 0x38
	[SerializeField]
	private LabelFilter _hoverFilter; //Field offset: 0x40
	[SerializeField]
	private LabelFilter _includeInSelectAllArmy; //Field offset: 0x48
	[SerializeField]
	private LabelFilter _revealedFilter; //Field offset: 0x50
	[SerializeField]
	private LabelFilter _variableBlockerFilter; //Field offset: 0x58
	[SerializeField]
	private LabelFilter _hqShockWaveFilter; //Field offset: 0x60
	[SerializeField]
	private ArmyFilterType _hqShockwaveArmyFilter; //Field offset: 0x68
	[SerializeField]
	private IntKey<PresentationLabel> _inCombatLabel; //Field offset: 0x6C
	[SerializeField]
	private IntKey<PresentationLabel> _killingBlowLabel; //Field offset: 0x70
	[SerializeField]
	private IntKey<PresentationLabel> _teleportOutLabel; //Field offset: 0x74
	[SerializeField]
	private IntKey<PresentationLabel> _teleportInLabel; //Field offset: 0x78
	[SerializeField]
	private IntKey<PresentationLabel> _activatingFlagLabel; //Field offset: 0x7C
	[SerializeField]
	private IntKey<PresentationLabel> _unitMoveFlagLabel; //Field offset: 0x80
	[SerializeField]
	private IntKey<PresentationLabel> _unitWarmupFlagLabel; //Field offset: 0x84
	[SerializeField]
	private IntKey<PresentationLabel> _unitAttackFlagLabel; //Field offset: 0x88
	[SerializeField]
	private IntKey<PresentationLabel> _unitCooldownFlagLabel; //Field offset: 0x8C
	[SerializeField]
	private IntKey<PresentationLabel> _onlyRevealedFlagLabel; //Field offset: 0x90
	[SerializeField]
	private IntKey<PresentationLabel> _unitNotMovingFlagLabel; //Field offset: 0x94
	[SerializeField]
	private IntKey<PresentationLabel> _unitNoAttackingFlagLabel; //Field offset: 0x98
	[SerializeField]
	private IntKey<PresentationLabel> _unitInAttackCycleFlagLabel; //Field offset: 0x9C
	[SerializeField]
	private IntKey<PresentationLabel> _selfDestructLabel; //Field offset: 0xA0
	[SerializeField]
	private IntKey<EntityLabel> _smallLabel; //Field offset: 0xA4
	[SerializeField]
	private IntKey<EntityLabel> _bigLabel; //Field offset: 0xA8
	[SerializeField]
	private IntKey<EntityLabel> _coreUnitLabel; //Field offset: 0xAC

	public IntKey<PresentationLabel> ActivatingFlagLabel
	{
		 get { } //Length: 4
	}

	public IntKey<EntityLabel> BigLabel
	{
		 get { } //Length: 7
	}

	public LabelFilter CloakedFilter
	{
		 get { } //Length: 5
	}

	public IntKey<EntityLabel> CoreUnitLabel
	{
		 get { } //Length: 7
	}

	public LabelFilter DeployedFilter
	{
		 get { } //Length: 5
	}

	public LabelFilter DetectorFilter
	{
		 get { } //Length: 5
	}

	public IntKey<PresentationLabel> EngagedLabel
	{
		 get { } //Length: 112
	}

	public LabelFilter FlyingFilter
	{
		 get { } //Length: 5
	}

	public LabelFilter HoverFilter
	{
		 get { } //Length: 5
	}

	public ArmyFilterType HQShockwaveArmyFilter
	{
		 get { } //Length: 4
	}

	public LabelFilter HqShockWaveFilter
	{
		 get { } //Length: 5
	}

	public LabelFilter ImmobileFilter
	{
		 get { } //Length: 5
	}

	public LabelFilter IncludeInSelectAllArmy
	{
		 get { } //Length: 5
	}

	public IntKey<PresentationLabel> InCombatLabel
	{
		 get { } //Length: 4
	}

	public IntKey<PresentationLabel> KillingBlowLabel
	{
		 get { } //Length: 4
	}

	public IntKey<PresentationLabel> OnlyRevealedFlagLabel
	{
		 get { } //Length: 7
	}

	public LabelFilter RevealedFilter
	{
		 get { } //Length: 5
	}

	public IntKey<PresentationLabel> SelfDestructLabel
	{
		 get { } //Length: 7
	}

	public IntKey<EntityLabel> SmallLabel
	{
		 get { } //Length: 7
	}

	public IntKey<PresentationLabel> TeleportInLabel
	{
		 get { } //Length: 4
	}

	public IntKey<PresentationLabel> TeleportOutLabel
	{
		 get { } //Length: 4
	}

	public IntKey<PresentationLabel> UnitAttackFlagLabel
	{
		 get { } //Length: 7
	}

	public IntKey<PresentationLabel> UnitCooldownFlagLabel
	{
		 get { } //Length: 7
	}

	public IntKey<PresentationLabel> UnitInAttackCycleFlagLabel
	{
		 get { } //Length: 7
	}

	public IntKey<PresentationLabel> UnitMoveFlagLabel
	{
		 get { } //Length: 7
	}

	public IntKey<PresentationLabel> UnitNotAttackingFlagLabel
	{
		 get { } //Length: 7
	}

	public IntKey<PresentationLabel> UnitNotMovingFlagLabel
	{
		 get { } //Length: 7
	}

	public IntKey<PresentationLabel> UnitWarmupFlagLabel
	{
		 get { } //Length: 7
	}

	public LabelFilter VariableBlockerFilter
	{
		 get { } //Length: 5
	}

	public GameFilters() { }

	public IntKey<PresentationLabel> get_ActivatingFlagLabel() { }

	public IntKey<EntityLabel> get_BigLabel() { }

	public LabelFilter get_CloakedFilter() { }

	public IntKey<EntityLabel> get_CoreUnitLabel() { }

	public LabelFilter get_DeployedFilter() { }

	public LabelFilter get_DetectorFilter() { }

	public IntKey<PresentationLabel> get_EngagedLabel() { }

	public LabelFilter get_FlyingFilter() { }

	public LabelFilter get_HoverFilter() { }

	public ArmyFilterType get_HQShockwaveArmyFilter() { }

	public LabelFilter get_HqShockWaveFilter() { }

	public LabelFilter get_ImmobileFilter() { }

	public LabelFilter get_IncludeInSelectAllArmy() { }

	public IntKey<PresentationLabel> get_InCombatLabel() { }

	public IntKey<PresentationLabel> get_KillingBlowLabel() { }

	public IntKey<PresentationLabel> get_OnlyRevealedFlagLabel() { }

	public LabelFilter get_RevealedFilter() { }

	public IntKey<PresentationLabel> get_SelfDestructLabel() { }

	public IntKey<EntityLabel> get_SmallLabel() { }

	public IntKey<PresentationLabel> get_TeleportInLabel() { }

	public IntKey<PresentationLabel> get_TeleportOutLabel() { }

	public IntKey<PresentationLabel> get_UnitAttackFlagLabel() { }

	public IntKey<PresentationLabel> get_UnitCooldownFlagLabel() { }

	public IntKey<PresentationLabel> get_UnitInAttackCycleFlagLabel() { }

	public IntKey<PresentationLabel> get_UnitMoveFlagLabel() { }

	public IntKey<PresentationLabel> get_UnitNotAttackingFlagLabel() { }

	public IntKey<PresentationLabel> get_UnitNotMovingFlagLabel() { }

	public IntKey<PresentationLabel> get_UnitWarmupFlagLabel() { }

	public LabelFilter get_VariableBlockerFilter() { }

	public GameFilters ToProto() { }

	public bool ValidatePresentationLabel(IntKey<PresentationLabel> value) { }

}

