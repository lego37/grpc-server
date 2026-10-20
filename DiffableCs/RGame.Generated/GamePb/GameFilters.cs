namespace GamePb;

public sealed class GameFilters : IMessage<GameFilters>, IMessage, IEquatable<GameFilters>, IDeepCloneable<GameFilters>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameFilters <.cctor>b__167_0() { }

	}

	private static readonly MessageParser<GameFilters> _parser; //Field offset: 0x0
	public const int TeleportOutPresentationLabelFieldNumber = 11; //Field offset: 0x0
	public const int TeleportInPresentationLabelFieldNumber = 12; //Field offset: 0x0
	public const int VariableBlockerFilterFieldNumber = 13; //Field offset: 0x0
	public const int InCombatPresentationLabelFieldNumber = 14; //Field offset: 0x0
	public const int CoreUnitLabelFieldNumber = 29; //Field offset: 0x0
	public const int UnitMoveFlagLabelFieldNumber = 15; //Field offset: 0x0
	public const int BigLabelFieldNumber = 28; //Field offset: 0x0
	public const int UnitWarmupFlagLabelFieldNumber = 16; //Field offset: 0x0
	public const int SmallLabelFieldNumber = 27; //Field offset: 0x0
	public const int UnitAttackFlagLabelFieldNumber = 17; //Field offset: 0x0
	public const int UnitInAttackCycleFlagLabelFieldNumber = 26; //Field offset: 0x0
	public const int UnitCooldownFlagLabelFieldNumber = 18; //Field offset: 0x0
	public const int SelfDestructFlagLabelFieldNumber = 25; //Field offset: 0x0
	public const int OnlyRevealedFlagLabelFieldNumber = 19; //Field offset: 0x0
	public const int UnitNotAttackingFlagLabelFieldNumber = 24; //Field offset: 0x0
	public const int HqShockwaveFilterFieldNumber = 20; //Field offset: 0x0
	public const int UnitNotMovingFlagLabelFieldNumber = 23; //Field offset: 0x0
	public const int HqShockwaveArmyFilterFieldNumber = 21; //Field offset: 0x0
	public const int KillingBlowPresentationLabelFieldNumber = 10; //Field offset: 0x0
	public const int UnitActivatingFlagLabelFieldNumber = 22; //Field offset: 0x0
	public const int RevealedFilterFieldNumber = 9; //Field offset: 0x0
	public const int EngagedPresentationLabelFieldNumber = 1; //Field offset: 0x0
	public const int CloakFilterFieldNumber = 2; //Field offset: 0x0
	public const int DetectorFilterFieldNumber = 3; //Field offset: 0x0
	public const int ImmobileFilterFieldNumber = 4; //Field offset: 0x0
	public const int FlyingFilterFieldNumber = 6; //Field offset: 0x0
	public const int HoverFilterFieldNumber = 7; //Field offset: 0x0
	public const int DeployedFilterFieldNumber = 5; //Field offset: 0x0
	public const int IncludeInSelectAllArmyFieldNumber = 8; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint engagedPresentationLabel_; //Field offset: 0x18
	private LabelFilter cloakFilter_; //Field offset: 0x20
	private LabelFilter detectorFilter_; //Field offset: 0x28
	private LabelFilter immobileFilter_; //Field offset: 0x30
	private LabelFilter deployedFilter_; //Field offset: 0x38
	private LabelFilter flyingFilter_; //Field offset: 0x40
	private LabelFilter hoverFilter_; //Field offset: 0x48
	private LabelFilter includeInSelectAllArmy_; //Field offset: 0x50
	private LabelFilter revealedFilter_; //Field offset: 0x58
	private uint killingBlowPresentationLabel_; //Field offset: 0x60
	private uint teleportOutPresentationLabel_; //Field offset: 0x64
	private uint teleportInPresentationLabel_; //Field offset: 0x68
	private LabelFilter variableBlockerFilter_; //Field offset: 0x70
	private uint inCombatPresentationLabel_; //Field offset: 0x78
	private uint unitMoveFlagLabel_; //Field offset: 0x7C
	private uint unitWarmupFlagLabel_; //Field offset: 0x80
	private uint unitAttackFlagLabel_; //Field offset: 0x84
	private uint unitCooldownFlagLabel_; //Field offset: 0x88
	private uint onlyRevealedFlagLabel_; //Field offset: 0x8C
	private LabelFilter hqShockwaveFilter_; //Field offset: 0x90
	private ArmyFilterType hqShockwaveArmyFilter_; //Field offset: 0x98
	private uint unitActivatingFlagLabel_; //Field offset: 0x9C
	private uint unitNotMovingFlagLabel_; //Field offset: 0xA0
	private uint unitNotAttackingFlagLabel_; //Field offset: 0xA4
	private uint selfDestructFlagLabel_; //Field offset: 0xA8
	private uint unitInAttackCycleFlagLabel_; //Field offset: 0xAC
	private uint smallLabel_; //Field offset: 0xB0
	private uint bigLabel_; //Field offset: 0xB4
	private uint coreUnitLabel_; //Field offset: 0xB8

	[DebuggerNonUserCode]
	public uint BigLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public LabelFilter CloakFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint CoreUnitLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public LabelFilter DeployedFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public LabelFilter DetectorFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint EngagedPresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public LabelFilter FlyingFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public LabelFilter HoverFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ArmyFilterType HqShockwaveArmyFilter
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public LabelFilter HqShockwaveFilter
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public LabelFilter ImmobileFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public LabelFilter IncludeInSelectAllArmy
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint InCombatPresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint KillingBlowPresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint OnlyRevealedFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameFilters> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public LabelFilter RevealedFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint SelfDestructFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint SmallLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint TeleportInPresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint TeleportOutPresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint UnitActivatingFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint UnitAttackFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint UnitCooldownFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint UnitInAttackCycleFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint UnitMoveFlagLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint UnitNotAttackingFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint UnitNotMovingFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint UnitWarmupFlagLabel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public LabelFilter VariableBlockerFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static GameFilters() { }

	[DebuggerNonUserCode]
	public GameFilters() { }

	[DebuggerNonUserCode]
	public GameFilters(GameFilters other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameFilters Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GameFilters other) { }

	public uint get_BigLabel() { }

	public LabelFilter get_CloakFilter() { }

	public uint get_CoreUnitLabel() { }

	public LabelFilter get_DeployedFilter() { }

	public static MessageDescriptor get_Descriptor() { }

	public LabelFilter get_DetectorFilter() { }

	public uint get_EngagedPresentationLabel() { }

	public LabelFilter get_FlyingFilter() { }

	public LabelFilter get_HoverFilter() { }

	public ArmyFilterType get_HqShockwaveArmyFilter() { }

	public LabelFilter get_HqShockwaveFilter() { }

	public LabelFilter get_ImmobileFilter() { }

	public LabelFilter get_IncludeInSelectAllArmy() { }

	public uint get_InCombatPresentationLabel() { }

	public uint get_KillingBlowPresentationLabel() { }

	public uint get_OnlyRevealedFlagLabel() { }

	public static MessageParser<GameFilters> get_Parser() { }

	public LabelFilter get_RevealedFilter() { }

	public uint get_SelfDestructFlagLabel() { }

	public uint get_SmallLabel() { }

	public uint get_TeleportInPresentationLabel() { }

	public uint get_TeleportOutPresentationLabel() { }

	public uint get_UnitActivatingFlagLabel() { }

	public uint get_UnitAttackFlagLabel() { }

	public uint get_UnitCooldownFlagLabel() { }

	public uint get_UnitInAttackCycleFlagLabel() { }

	public uint get_UnitMoveFlagLabel() { }

	public uint get_UnitNotAttackingFlagLabel() { }

	public uint get_UnitNotMovingFlagLabel() { }

	public uint get_UnitWarmupFlagLabel() { }

	public LabelFilter get_VariableBlockerFilter() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameFilters other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BigLabel(uint value) { }

	public void set_CloakFilter(LabelFilter value) { }

	public void set_CoreUnitLabel(uint value) { }

	public void set_DeployedFilter(LabelFilter value) { }

	public void set_DetectorFilter(LabelFilter value) { }

	public void set_EngagedPresentationLabel(uint value) { }

	public void set_FlyingFilter(LabelFilter value) { }

	public void set_HoverFilter(LabelFilter value) { }

	public void set_HqShockwaveArmyFilter(ArmyFilterType value) { }

	public void set_HqShockwaveFilter(LabelFilter value) { }

	public void set_ImmobileFilter(LabelFilter value) { }

	public void set_IncludeInSelectAllArmy(LabelFilter value) { }

	public void set_InCombatPresentationLabel(uint value) { }

	public void set_KillingBlowPresentationLabel(uint value) { }

	public void set_OnlyRevealedFlagLabel(uint value) { }

	public void set_RevealedFilter(LabelFilter value) { }

	public void set_SelfDestructFlagLabel(uint value) { }

	public void set_SmallLabel(uint value) { }

	public void set_TeleportInPresentationLabel(uint value) { }

	public void set_TeleportOutPresentationLabel(uint value) { }

	public void set_UnitActivatingFlagLabel(uint value) { }

	public void set_UnitAttackFlagLabel(uint value) { }

	public void set_UnitCooldownFlagLabel(uint value) { }

	public void set_UnitInAttackCycleFlagLabel(uint value) { }

	public void set_UnitMoveFlagLabel(uint value) { }

	public void set_UnitNotAttackingFlagLabel(uint value) { }

	public void set_UnitNotMovingFlagLabel(uint value) { }

	public void set_UnitWarmupFlagLabel(uint value) { }

	public void set_VariableBlockerFilter(LabelFilter value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

