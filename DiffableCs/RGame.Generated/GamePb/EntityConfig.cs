namespace GamePb;

public sealed class EntityConfig : IMessage<EntityConfig>, IMessage, IEquatable<EntityConfig>, IDeepCloneable<EntityConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EntityConfig <.cctor>b__167_0() { }

	}

	private static readonly MessageParser<EntityConfig> _parser; //Field offset: 0x0
	public const int OutOfCombatUpgradesFieldNumber = 12; //Field offset: 0x0
	public const int FowPersistenceFieldNumber = 13; //Field offset: 0x0
	public const int UseGridLockedPlacementRulesFieldNumber = 31; //Field offset: 0x0
	public const int OverrideActivationTimeFieldNumber = 15; //Field offset: 0x0
	public const int ResourceCostFieldNumber = 16; //Field offset: 0x0
	public const int PrerequisiteFieldNumber = 17; //Field offset: 0x0
	public const int ChargesFieldNumber = 18; //Field offset: 0x0
	public const int ValidPlacementRadiusFieldNumber = 20; //Field offset: 0x0
	public const int HardpointsFieldNumber = 11; //Field offset: 0x0
	public const int DeckSlotFlagsFieldNumber = 21; //Field offset: 0x0
	public const int AimingReturnDelayFieldNumber = 23; //Field offset: 0x0
	public const int LeaderPriorityFieldNumber = 24; //Field offset: 0x0
	public const int SelectableFieldNumber = 25; //Field offset: 0x0
	public const int TargetableFieldNumber = 26; //Field offset: 0x0
	public const int PlacementRandomRotationFieldNumber = 27; //Field offset: 0x0
	public const int AttackConfigFieldNumber = 28; //Field offset: 0x0
	public const int CastTypeFieldNumber = 29; //Field offset: 0x0
	public const int PlacementNeedsVisionFieldNumber = 30; //Field offset: 0x0
	public const int AimingTurnSpeedFieldNumber = 22; //Field offset: 0x0
	public const int UpgradesFieldNumber = 10; //Field offset: 0x0
	public const int PlacementRadiusFieldNumber = 14; //Field offset: 0x0
	public const int UnitRadiusFieldNumber = 2; //Field offset: 0x0
	public const int LabelsFieldNumber = 9; //Field offset: 0x0
	public const int TurnSpeedFieldNumber = 5; //Field offset: 0x0
	public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
	public const int VisionRangeFieldNumber = 6; //Field offset: 0x0
	public const int AttributesFieldNumber = 8; //Field offset: 0x0
	public const int AbilitiesFieldNumber = 7; //Field offset: 0x0
	public const int SupplyCostFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_abilities_codec; //Field offset: 0x8
	private static readonly FieldCodec<EntityAttribute> _repeated_attributes_codec; //Field offset: 0x10
	private static readonly FieldCodec<UInt32> _repeated_labels_codec; //Field offset: 0x18
	private static readonly FieldCodec<UnitUpgrade> _repeated_upgrades_codec; //Field offset: 0x20
	private static readonly FieldCodec<Hardpoint> _repeated_hardpoints_codec; //Field offset: 0x28
	private static readonly FieldCodec<OutOfCombatUpgrade> _repeated_outOfCombatUpgrades_codec; //Field offset: 0x30
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint entityType_; //Field offset: 0x18
	private long unitRadius_; //Field offset: 0x20
	private long supplyCost_; //Field offset: 0x28
	private long turnSpeed_; //Field offset: 0x30
	private long visionRange_; //Field offset: 0x38
	private readonly RepeatedField<UInt32> abilities_; //Field offset: 0x40
	private readonly RepeatedField<EntityAttribute> attributes_; //Field offset: 0x48
	private readonly RepeatedField<UInt32> labels_; //Field offset: 0x50
	private readonly RepeatedField<UnitUpgrade> upgrades_; //Field offset: 0x58
	private readonly RepeatedField<Hardpoint> hardpoints_; //Field offset: 0x60
	private readonly RepeatedField<OutOfCombatUpgrade> outOfCombatUpgrades_; //Field offset: 0x68
	private FoWPersistenceType fowPersistence_; //Field offset: 0x70
	private long placementRadius_; //Field offset: 0x78
	private long overrideActivationTime_; //Field offset: 0x80
	private ResourceCost resourceCost_; //Field offset: 0x88
	private Prerequisite prerequisite_; //Field offset: 0x90
	private Charges charges_; //Field offset: 0x98
	private long validPlacementRadius_; //Field offset: 0xA0
	private uint deckSlotFlags_; //Field offset: 0xA8
	private long aimingTurnSpeed_; //Field offset: 0xB0
	private long aimingReturnDelay_; //Field offset: 0xB8
	private long leaderPriority_; //Field offset: 0xC0
	private bool selectable_; //Field offset: 0xC8
	private bool targetable_; //Field offset: 0xC9
	private long placementRandomRotation_; //Field offset: 0xD0
	private AttackConfig attackConfig_; //Field offset: 0xD8
	private EntityCast castType_; //Field offset: 0xE0
	private bool placementNeedsVision_; //Field offset: 0xE4
	private bool useGridLockedPlacementRules_; //Field offset: 0xE5

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> Abilities
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long AimingReturnDelay
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long AimingTurnSpeed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public AttackConfig AttackConfig
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<EntityAttribute> Attributes
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public EntityCast CastType
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public Charges Charges
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint DeckSlotFlags
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint EntityType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public FoWPersistenceType FowPersistence
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<Hardpoint> Hardpoints
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> Labels
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long LeaderPriority
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public RepeatedField<OutOfCombatUpgrade> OutOfCombatUpgrades
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long OverrideActivationTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public static MessageParser<EntityConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool PlacementNeedsVision
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long PlacementRadius
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long PlacementRandomRotation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public Prerequisite Prerequisite
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ResourceCost ResourceCost
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool Selectable
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long SupplyCost
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool Targetable
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long TurnSpeed
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long UnitRadius
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UnitUpgrade> Upgrades
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool UseGridLockedPlacementRules
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public long ValidPlacementRadius
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public long VisionRange
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static EntityConfig() { }

	[DebuggerNonUserCode]
	public EntityConfig() { }

	[DebuggerNonUserCode]
	public EntityConfig(EntityConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EntityConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EntityConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_Abilities() { }

	public long get_AimingReturnDelay() { }

	public long get_AimingTurnSpeed() { }

	public AttackConfig get_AttackConfig() { }

	public RepeatedField<EntityAttribute> get_Attributes() { }

	public EntityCast get_CastType() { }

	public Charges get_Charges() { }

	public uint get_DeckSlotFlags() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_EntityType() { }

	public FoWPersistenceType get_FowPersistence() { }

	public RepeatedField<Hardpoint> get_Hardpoints() { }

	public RepeatedField<UInt32> get_Labels() { }

	public long get_LeaderPriority() { }

	public RepeatedField<OutOfCombatUpgrade> get_OutOfCombatUpgrades() { }

	public long get_OverrideActivationTime() { }

	public static MessageParser<EntityConfig> get_Parser() { }

	public bool get_PlacementNeedsVision() { }

	public long get_PlacementRadius() { }

	public long get_PlacementRandomRotation() { }

	public Prerequisite get_Prerequisite() { }

	public ResourceCost get_ResourceCost() { }

	public bool get_Selectable() { }

	public long get_SupplyCost() { }

	public bool get_Targetable() { }

	public long get_TurnSpeed() { }

	public long get_UnitRadius() { }

	public RepeatedField<UnitUpgrade> get_Upgrades() { }

	public bool get_UseGridLockedPlacementRules() { }

	public long get_ValidPlacementRadius() { }

	public long get_VisionRange() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EntityConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AimingReturnDelay(long value) { }

	public void set_AimingTurnSpeed(long value) { }

	public void set_AttackConfig(AttackConfig value) { }

	public void set_CastType(EntityCast value) { }

	public void set_Charges(Charges value) { }

	public void set_DeckSlotFlags(uint value) { }

	public void set_EntityType(uint value) { }

	public void set_FowPersistence(FoWPersistenceType value) { }

	public void set_LeaderPriority(long value) { }

	public void set_OverrideActivationTime(long value) { }

	public void set_PlacementNeedsVision(bool value) { }

	public void set_PlacementRadius(long value) { }

	public void set_PlacementRandomRotation(long value) { }

	public void set_Prerequisite(Prerequisite value) { }

	public void set_ResourceCost(ResourceCost value) { }

	public void set_Selectable(bool value) { }

	public void set_SupplyCost(long value) { }

	public void set_Targetable(bool value) { }

	public void set_TurnSpeed(long value) { }

	public void set_UnitRadius(long value) { }

	public void set_UseGridLockedPlacementRules(bool value) { }

	public void set_ValidPlacementRadius(long value) { }

	public void set_VisionRange(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

