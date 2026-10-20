namespace GamePb;

public sealed class AttackConfig : IMessage<AttackConfig>, IMessage, IEquatable<AttackConfig>, IDeepCloneable<AttackConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AttackConfig <.cctor>b__72_0() { }

	}

	private static readonly MessageParser<AttackConfig> _parser; //Field offset: 0x0
	public const int SecondaryWeaponDataFieldNumber = 7; //Field offset: 0x0
	public const int TargetPriorityFiltersKeyFieldNumber = 9; //Field offset: 0x0
	public const int UpgradesFieldNumber = 6; //Field offset: 0x0
	public const int SplashDamageFilterFieldNumber = 10; //Field offset: 0x0
	public const int SelfDestructFieldNumber = 5; //Field offset: 0x0
	public const int ProjectileDataFieldNumber = 4; //Field offset: 0x0
	public const int WarmUpTimeFieldNumber = 2; //Field offset: 0x0
	public const int AllowWhileMovingFieldNumber = 1; //Field offset: 0x0
	public const int FiringArcHalfAngleFieldNumber = 3; //Field offset: 0x0
	public const int TargetAbilityConstraintFieldNumber = 8; //Field offset: 0x0
	private static readonly FieldCodec<AttackAbilityUpgrade> _repeated_upgrades_codec; //Field offset: 0x8
	private static readonly FieldCodec<WeaponConfig> _repeated_secondaryWeaponData_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool allowWhileMoving_; //Field offset: 0x18
	private long warmUpTime_; //Field offset: 0x20
	private long firingArcHalfAngle_; //Field offset: 0x28
	private ProjectileConfig projectileData_; //Field offset: 0x30
	private bool selfDestruct_; //Field offset: 0x38
	private readonly RepeatedField<AttackAbilityUpgrade> upgrades_; //Field offset: 0x40
	private readonly RepeatedField<WeaponConfig> secondaryWeaponData_; //Field offset: 0x48
	private TargetAbilityConstraint targetAbilityConstraint_; //Field offset: 0x50
	private uint targetPriorityFiltersKey_; //Field offset: 0x58
	private LabelFilter splashDamageFilter_; //Field offset: 0x60

	[DebuggerNonUserCode]
	public bool AllowWhileMoving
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
	public long FiringArcHalfAngle
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<AttackConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProjectileConfig ProjectileData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeaponConfig> SecondaryWeaponData
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool SelfDestruct
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public LabelFilter SplashDamageFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public TargetAbilityConstraint TargetAbilityConstraint
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint TargetPriorityFiltersKey
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<AttackAbilityUpgrade> Upgrades
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long WarmUpTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static AttackConfig() { }

	[DebuggerNonUserCode]
	public AttackConfig() { }

	[DebuggerNonUserCode]
	public AttackConfig(AttackConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AttackConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AttackConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_AllowWhileMoving() { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_FiringArcHalfAngle() { }

	public static MessageParser<AttackConfig> get_Parser() { }

	public ProjectileConfig get_ProjectileData() { }

	public RepeatedField<WeaponConfig> get_SecondaryWeaponData() { }

	public bool get_SelfDestruct() { }

	public LabelFilter get_SplashDamageFilter() { }

	public TargetAbilityConstraint get_TargetAbilityConstraint() { }

	public uint get_TargetPriorityFiltersKey() { }

	public RepeatedField<AttackAbilityUpgrade> get_Upgrades() { }

	public long get_WarmUpTime() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AttackConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AllowWhileMoving(bool value) { }

	public void set_FiringArcHalfAngle(long value) { }

	public void set_ProjectileData(ProjectileConfig value) { }

	public void set_SelfDestruct(bool value) { }

	public void set_SplashDamageFilter(LabelFilter value) { }

	public void set_TargetAbilityConstraint(TargetAbilityConstraint value) { }

	public void set_TargetPriorityFiltersKey(uint value) { }

	public void set_WarmUpTime(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

