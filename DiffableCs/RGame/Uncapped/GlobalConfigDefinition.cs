namespace Uncapped;

[CreateAssetMenu(fileName = "GlobalConfigDefinition", menuName = "Scriptable Objects/Global Configuration")]
public class GlobalConfigDefinition : ScriptableObject
{
	[SerializeField]
	private DeckConfiguration _deckConfiguration; //Field offset: 0x18
	[SerializeField]
	private IntKey<UnitType> _workerUnitType; //Field offset: 0x20
	[SerializeField]
	private IntKey<UnitType> _hqUnitType; //Field offset: 0x24
	[SerializeField]
	private IntKey<UnitType> _expansionBuiltUnitType; //Field offset: 0x28
	[SerializeField]
	private IntKey<UnitType> _expansionDormantUnitType; //Field offset: 0x2C
	[SerializeField]
	private IntKey<PresentationLabel> _unitHitByAttackLabel; //Field offset: 0x30
	[SerializeField]
	private float _delayedCommandTime; //Field offset: 0x34
	[SerializeField]
	private int _pregameCountdownLength; //Field offset: 0x38
	[SerializeField]
	private int _gameLength; //Field offset: 0x3C
	[SerializeField]
	private int _surrenderCooldownTime; //Field offset: 0x40
	[SerializeField]
	private int _balanceOfPowerLength; //Field offset: 0x44
	[SerializeField]
	private int _maxQueuedCommands; //Field offset: 0x48
	[SerializeField]
	private SuddenDeathRules[] _suddenDeathRules; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Cadence used for ping type that have the cadence flag 'Global'")]
	private CadenceRules _pingCadenceRules; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Cadence used for ping type that have the cadence flag 'Additional'")]
	private CadenceRules _pingAdditionalCadenceRules; //Field offset: 0x60
	[SerializeField]
	private CadenceRules _sprayCadenceRules; //Field offset: 0x68
	[SerializeField]
	private CadenceRules _emoteCadenceRules; //Field offset: 0x70
	[SerializeField]
	private GlobalOutOfCombat _outOfCombat; //Field offset: 0x78
	[SerializeField]
	private float _timeUntilOutOfCombat; //Field offset: 0x80
	[SerializeField]
	private float _workerBuildTime; //Field offset: 0x84
	[SerializeField]
	private int _hqHealthIncreasePerSupply; //Field offset: 0x88
	[SerializeField]
	private int _supplyCapacity; //Field offset: 0x8C
	[SerializeField]
	private float _hqResourceBaseMultiplier; //Field offset: 0x90
	[SerializeField]
	private int _primaryFundPerWorkerPerMinute; //Field offset: 0x94
	[SerializeField]
	private int _secondaryFundPerWorkerPerMinute; //Field offset: 0x98
	[SerializeField]
	private int _startingAmountPrimaryResource; //Field offset: 0x9C
	[SerializeField]
	private int _startingAmountSecondaryResource; //Field offset: 0xA0
	[SerializeField]
	private float _maxEntityFollowDistance; //Field offset: 0xA4
	[SerializeField]
	private float _minEntityAgroRange; //Field offset: 0xA8
	[SerializeField]
	private float _stickyTargetForgetRange; //Field offset: 0xAC
	[SerializeField]
	private float _callForHelpDistance; //Field offset: 0xB0
	[SerializeField]
	private float _fleeDistance; //Field offset: 0xB4
	[SerializeField]
	private float _activationTime; //Field offset: 0xB8
	[SerializeField]
	private float _idleTimeBeforeReturningToOrigin; //Field offset: 0xBC
	[SerializeField]
	private float _idleTimeAfterArrivalAcceptingDisplacement; //Field offset: 0xC0
	[SerializeField]
	private float _visionLingerTime; //Field offset: 0xC4
	[SerializeField]
	private bool _inheritLabelsToLingerVision; //Field offset: 0xC8
	[SerializeField]
	private float _flyingHeight; //Field offset: 0xCC
	[SerializeField]
	private float _hqShockWaveRadius; //Field offset: 0xD0
	[SerializeField]
	private float _hqShockWaveSpeed; //Field offset: 0xD4
	[SerializeField]
	private float _hqShockWaveDelay; //Field offset: 0xD8
	[SerializeField]
	private GameFilters _gameFilters; //Field offset: 0xE0
	[SerializeField]
	private bool _allowDualResearch; //Field offset: 0xE8

	public float ActivationTime
	{
		 get { } //Length: 9
	}

	public bool AllowDualResearch
	{
		 get { } //Length: 8
	}

	public int BalanceOfPowerLength
	{
		 get { } //Length: 4
	}

	public float CallForHelpDistance
	{
		 get { } //Length: 9
	}

	public DeckConfiguration DeckConfiguration
	{
		 get { } //Length: 5
	}

	public float DelayedCommandTime
	{
		 get { } //Length: 6
	}

	public CadenceRules EmoteCadenceRules
	{
		 get { } //Length: 5
	}

	public IntKey<UnitType> ExpansionBuiltUnitType
	{
		 get { } //Length: 4
	}

	public IntKey<UnitType> ExpansionDormantUnitType
	{
		 get { } //Length: 4
	}

	public float FleeDistance
	{
		 get { } //Length: 9
	}

	public float FlyingHeight
	{
		 get { } //Length: 9
	}

	public GameFilters GameFilters
	{
		 get { } //Length: 8
	}

	public int GameLength
	{
		 get { } //Length: 4
	}

	public int HQHealthIncreasePerSupply
	{
		 get { } //Length: 7
	}

	public float HqResourceBaseMultiplier
	{
		 get { } //Length: 9
	}

	public float HqShockWaveDelay
	{
		 get { } //Length: 9
	}

	public float HqShockWaveRadius
	{
		 get { } //Length: 9
	}

	public float HqShockWaveSpeed
	{
		 get { } //Length: 9
	}

	public IntKey<UnitType> HQUnitType
	{
		 get { } //Length: 4
	}

	public float IdleTimeAfterArrivalAcceptingDisplacement
	{
		 get { } //Length: 9
	}

	public float IdleTimeBeforeReturningToOrigin
	{
		 get { } //Length: 9
	}

	public bool InheritLabelsToLingerVision
	{
		 get { } //Length: 8
	}

	public float MaxEntityFollowDistance
	{
		 get { } //Length: 9
	}

	public int MaxQueuedCommands
	{
		 get { } //Length: 4
	}

	public float MinEntityAgroRange
	{
		 get { } //Length: 9
	}

	public GlobalOutOfCombat OutOfCombat
	{
		 get { } //Length: 5
	}

	public CadenceRules PingAdditionalCadenceRules
	{
		 get { } //Length: 5
	}

	public CadenceRules PingCadenceRules
	{
		 get { } //Length: 5
	}

	public int PregameCountdownLength
	{
		 get { } //Length: 4
	}

	public int PrimaryFundPerWorkerPerMinute
	{
		 get { } //Length: 7
	}

	public int SecondaryFundPerWorkerPerMinute
	{
		 get { } //Length: 7
	}

	public CadenceRules SprayCadenceRules
	{
		 get { } //Length: 5
	}

	public int StartingAmountPrimaryResource
	{
		 get { } //Length: 7
	}

	public int StartingAmountSecondaryResource
	{
		 get { } //Length: 7
	}

	public float StickyTargetForgetRange
	{
		 get { } //Length: 9
	}

	public SuddenDeathRules[] SuddenDeathRules
	{
		 get { } //Length: 5
	}

	public int SupplyCapacity
	{
		 get { } //Length: 7
	}

	public int SurrenderCooldownTime
	{
		 get { } //Length: 4
	}

	public float TimeUntilOutOfCombat
	{
		 get { } //Length: 9
	}

	public IntKey<PresentationLabel> UnitHitByAttackLabel
	{
		 get { } //Length: 4
	}

	public float VisionLingerTime
	{
		 get { } //Length: 9
	}

	public float WorkerBuildTime
	{
		 get { } //Length: 9
	}

	public IntKey<UnitType> WorkerUnitType
	{
		 get { } //Length: 4
	}

	public GlobalConfigDefinition() { }

	public float get_ActivationTime() { }

	public bool get_AllowDualResearch() { }

	public int get_BalanceOfPowerLength() { }

	public float get_CallForHelpDistance() { }

	public DeckConfiguration get_DeckConfiguration() { }

	public float get_DelayedCommandTime() { }

	public CadenceRules get_EmoteCadenceRules() { }

	public IntKey<UnitType> get_ExpansionBuiltUnitType() { }

	public IntKey<UnitType> get_ExpansionDormantUnitType() { }

	public float get_FleeDistance() { }

	public float get_FlyingHeight() { }

	public GameFilters get_GameFilters() { }

	public int get_GameLength() { }

	public int get_HQHealthIncreasePerSupply() { }

	public float get_HqResourceBaseMultiplier() { }

	public float get_HqShockWaveDelay() { }

	public float get_HqShockWaveRadius() { }

	public float get_HqShockWaveSpeed() { }

	public IntKey<UnitType> get_HQUnitType() { }

	public float get_IdleTimeAfterArrivalAcceptingDisplacement() { }

	public float get_IdleTimeBeforeReturningToOrigin() { }

	public bool get_InheritLabelsToLingerVision() { }

	public float get_MaxEntityFollowDistance() { }

	public int get_MaxQueuedCommands() { }

	public float get_MinEntityAgroRange() { }

	public GlobalOutOfCombat get_OutOfCombat() { }

	public CadenceRules get_PingAdditionalCadenceRules() { }

	public CadenceRules get_PingCadenceRules() { }

	public int get_PregameCountdownLength() { }

	public int get_PrimaryFundPerWorkerPerMinute() { }

	public int get_SecondaryFundPerWorkerPerMinute() { }

	public CadenceRules get_SprayCadenceRules() { }

	public int get_StartingAmountPrimaryResource() { }

	public int get_StartingAmountSecondaryResource() { }

	public float get_StickyTargetForgetRange() { }

	public SuddenDeathRules[] get_SuddenDeathRules() { }

	public int get_SupplyCapacity() { }

	public int get_SurrenderCooldownTime() { }

	public float get_TimeUntilOutOfCombat() { }

	public IntKey<PresentationLabel> get_UnitHitByAttackLabel() { }

	public float get_VisionLingerTime() { }

	public float get_WorkerBuildTime() { }

	public IntKey<UnitType> get_WorkerUnitType() { }

}

