namespace GamePb;

public sealed class AbilityConfig : IMessage<AbilityConfig>, IMessage, IEquatable<AbilityConfig>, IDeepCloneable<AbilityConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AbilityConfig <.cctor>b__164_0() { }

	}

	internal enum AbilityOneofCase
	{
		None = 0,
		MoveAbility = 10,
		AttackAbility = 11,
		ApplyStatusEffectsAbility = 12,
		HoldPositionAbility = 13,
		UpgradeAbility = 14,
		RallyPointAbility = 15,
		PatrolAbility = 16,
		SpawnWorkerAbility = 17,
		WorkerAbility = 18,
		BuildExpansionAbility = 19,
		SetupAbility = 20,
		LoadtargetAbility = 21,
		EntertargetAbility = 22,
		UnloadAbility = 23,
		SelfDestructAbility = 24,
		CreateUnitFromDeckAbility = 25,
		PerformActionAbility = 26,
		ContinuesAreaDamageAbility = 27,
		DespawnAbility = 28,
		CancelDelayedCommandAbility = 29,
		SelfDestructDeniedAbility = 30,
		AttachUnitArmyAbility = 31,
		GrantImmunityArmyAbility = 32,
		GrantModifierArmyAbility = 33,
	}

	private static readonly MessageParser<AbilityConfig> _parser; //Field offset: 0x0
	public const int PatrolAbilityFieldNumber = 16; //Field offset: 0x0
	public const int SpawnWorkerAbilityFieldNumber = 17; //Field offset: 0x0
	public const int WorkerAbilityFieldNumber = 18; //Field offset: 0x0
	public const int BuildExpansionAbilityFieldNumber = 19; //Field offset: 0x0
	public const int SetupAbilityFieldNumber = 20; //Field offset: 0x0
	public const int LoadtargetAbilityFieldNumber = 21; //Field offset: 0x0
	public const int EntertargetAbilityFieldNumber = 22; //Field offset: 0x0
	public const int UnloadAbilityFieldNumber = 23; //Field offset: 0x0
	public const int RallyPointAbilityFieldNumber = 15; //Field offset: 0x0
	public const int SelfDestructAbilityFieldNumber = 24; //Field offset: 0x0
	public const int PerformActionAbilityFieldNumber = 26; //Field offset: 0x0
	public const int ContinuesAreaDamageAbilityFieldNumber = 27; //Field offset: 0x0
	public const int DespawnAbilityFieldNumber = 28; //Field offset: 0x0
	public const int CancelDelayedCommandAbilityFieldNumber = 29; //Field offset: 0x0
	public const int SelfDestructDeniedAbilityFieldNumber = 30; //Field offset: 0x0
	public const int AttachUnitArmyAbilityFieldNumber = 31; //Field offset: 0x0
	public const int GrantImmunityArmyAbilityFieldNumber = 32; //Field offset: 0x0
	public const int GrantModifierArmyAbilityFieldNumber = 33; //Field offset: 0x0
	public const int CreateUnitFromDeckAbilityFieldNumber = 25; //Field offset: 0x0
	public const int UpgradeAbilityFieldNumber = 14; //Field offset: 0x0
	public const int HoldPositionAbilityFieldNumber = 13; //Field offset: 0x0
	public const int ApplyStatusEffectsAbilityFieldNumber = 12; //Field offset: 0x0
	public const int CanExecuteImmediatelyFieldNumber = 1; //Field offset: 0x0
	public const int ResourceCostFieldNumber = 2; //Field offset: 0x0
	public const int PrerequisiteFieldNumber = 3; //Field offset: 0x0
	public const int ChargesFieldNumber = 4; //Field offset: 0x0
	public const int DelayableFieldNumber = 6; //Field offset: 0x0
	public const int OptionalTargetAbilityConstraintFieldNumber = 5; //Field offset: 0x0
	public const int KeyFieldNumber = 8; //Field offset: 0x0
	public const int MoveAbilityFieldNumber = 10; //Field offset: 0x0
	public const int AttackAbilityFieldNumber = 11; //Field offset: 0x0
	public const int ExecuteImmediatelyFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool canExecuteImmediately_; //Field offset: 0x18
	private ResourceCost resourceCost_; //Field offset: 0x20
	private Prerequisite prerequisite_; //Field offset: 0x28
	private Charges charges_; //Field offset: 0x30
	private TargetAbilityConstraint optionalTargetAbilityConstraint_; //Field offset: 0x38
	private bool delayable_; //Field offset: 0x40
	private bool executeImmediately_; //Field offset: 0x41
	private uint key_; //Field offset: 0x44
	private object ability_; //Field offset: 0x48
	private AbilityOneofCase abilityCase_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public AbilityOneofCase AbilityCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ApplyStatusEffectsAbility ApplyStatusEffectsAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public AttachUnitArmyAbility AttachUnitArmyAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public AttackAbility AttackAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public BuildExpansionAbility BuildExpansionAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CancelDelayedCommandAbility CancelDelayedCommandAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public bool CanExecuteImmediately
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public Charges Charges
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ContinuesAreaDamageAbility ContinuesAreaDamageAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CreateUnitFromDeckAbility CreateUnitFromDeckAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public bool Delayable
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public DespawnAbility DespawnAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public EnterTargetAbility EntertargetAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public bool ExecuteImmediately
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GrantImmunityArmyAbility GrantImmunityArmyAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GrantModifierArmyAbility GrantModifierArmyAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public HoldPositionAbility HoldPositionAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public uint Key
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public LoadTargetAbility LoadtargetAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MoveAbility MoveAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public TargetAbilityConstraint OptionalTargetAbilityConstraint
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<AbilityConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PatrolAbility PatrolAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PerformActionAbility PerformActionAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public Prerequisite Prerequisite
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RallyPointAbility RallyPointAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ResourceCost ResourceCost
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SelfDestructAbility SelfDestructAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SelfDestructDeniedAbility SelfDestructDeniedAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SetupAbility SetupAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SpawnWorkerAbility SpawnWorkerAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UnloadAbility UnloadAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpgradeAbility UpgradeAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public WorkerAbility WorkerAbility
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static AbilityConfig() { }

	[DebuggerNonUserCode]
	public AbilityConfig() { }

	[DebuggerNonUserCode]
	public AbilityConfig(AbilityConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearAbility() { }

	[DebuggerNonUserCode]
	public override AbilityConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AbilityConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AbilityOneofCase get_AbilityCase() { }

	public ApplyStatusEffectsAbility get_ApplyStatusEffectsAbility() { }

	public AttachUnitArmyAbility get_AttachUnitArmyAbility() { }

	public AttackAbility get_AttackAbility() { }

	public BuildExpansionAbility get_BuildExpansionAbility() { }

	public CancelDelayedCommandAbility get_CancelDelayedCommandAbility() { }

	public bool get_CanExecuteImmediately() { }

	public Charges get_Charges() { }

	public ContinuesAreaDamageAbility get_ContinuesAreaDamageAbility() { }

	public CreateUnitFromDeckAbility get_CreateUnitFromDeckAbility() { }

	public bool get_Delayable() { }

	public static MessageDescriptor get_Descriptor() { }

	public DespawnAbility get_DespawnAbility() { }

	public EnterTargetAbility get_EntertargetAbility() { }

	public bool get_ExecuteImmediately() { }

	public GrantImmunityArmyAbility get_GrantImmunityArmyAbility() { }

	public GrantModifierArmyAbility get_GrantModifierArmyAbility() { }

	public HoldPositionAbility get_HoldPositionAbility() { }

	public uint get_Key() { }

	public LoadTargetAbility get_LoadtargetAbility() { }

	public MoveAbility get_MoveAbility() { }

	public TargetAbilityConstraint get_OptionalTargetAbilityConstraint() { }

	public static MessageParser<AbilityConfig> get_Parser() { }

	public PatrolAbility get_PatrolAbility() { }

	public PerformActionAbility get_PerformActionAbility() { }

	public Prerequisite get_Prerequisite() { }

	public RallyPointAbility get_RallyPointAbility() { }

	public ResourceCost get_ResourceCost() { }

	public SelfDestructAbility get_SelfDestructAbility() { }

	public SelfDestructDeniedAbility get_SelfDestructDeniedAbility() { }

	public SetupAbility get_SetupAbility() { }

	public SpawnWorkerAbility get_SpawnWorkerAbility() { }

	public UnloadAbility get_UnloadAbility() { }

	public UpgradeAbility get_UpgradeAbility() { }

	public WorkerAbility get_WorkerAbility() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AbilityConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ApplyStatusEffectsAbility(ApplyStatusEffectsAbility value) { }

	public void set_AttachUnitArmyAbility(AttachUnitArmyAbility value) { }

	public void set_AttackAbility(AttackAbility value) { }

	public void set_BuildExpansionAbility(BuildExpansionAbility value) { }

	public void set_CancelDelayedCommandAbility(CancelDelayedCommandAbility value) { }

	public void set_CanExecuteImmediately(bool value) { }

	public void set_Charges(Charges value) { }

	public void set_ContinuesAreaDamageAbility(ContinuesAreaDamageAbility value) { }

	public void set_CreateUnitFromDeckAbility(CreateUnitFromDeckAbility value) { }

	public void set_Delayable(bool value) { }

	public void set_DespawnAbility(DespawnAbility value) { }

	public void set_EntertargetAbility(EnterTargetAbility value) { }

	public void set_ExecuteImmediately(bool value) { }

	public void set_GrantImmunityArmyAbility(GrantImmunityArmyAbility value) { }

	public void set_GrantModifierArmyAbility(GrantModifierArmyAbility value) { }

	public void set_HoldPositionAbility(HoldPositionAbility value) { }

	public void set_Key(uint value) { }

	public void set_LoadtargetAbility(LoadTargetAbility value) { }

	public void set_MoveAbility(MoveAbility value) { }

	public void set_OptionalTargetAbilityConstraint(TargetAbilityConstraint value) { }

	public void set_PatrolAbility(PatrolAbility value) { }

	public void set_PerformActionAbility(PerformActionAbility value) { }

	public void set_Prerequisite(Prerequisite value) { }

	public void set_RallyPointAbility(RallyPointAbility value) { }

	public void set_ResourceCost(ResourceCost value) { }

	public void set_SelfDestructAbility(SelfDestructAbility value) { }

	public void set_SelfDestructDeniedAbility(SelfDestructDeniedAbility value) { }

	public void set_SetupAbility(SetupAbility value) { }

	public void set_SpawnWorkerAbility(SpawnWorkerAbility value) { }

	public void set_UnloadAbility(UnloadAbility value) { }

	public void set_UpgradeAbility(UpgradeAbility value) { }

	public void set_WorkerAbility(WorkerAbility value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

