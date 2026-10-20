namespace GamePb;

public sealed class WeaponConfig : IMessage<WeaponConfig>, IMessage, IEquatable<WeaponConfig>, IDeepCloneable<WeaponConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WeaponConfig <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<WeaponConfig> _parser; //Field offset: 0x0
	public const int TargetFilterFieldNumber = 1; //Field offset: 0x0
	public const int MaxTargetRangeFieldNumber = 2; //Field offset: 0x0
	public const int PresentationLabelFieldNumber = 3; //Field offset: 0x0
	public const int ProjectileFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LabelFilter targetFilter_; //Field offset: 0x18
	private OptionalInt64 maxTargetRange_; //Field offset: 0x20
	private uint presentationLabel_; //Field offset: 0x28
	private ProjectileConfig projectile_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public OptionalInt64 MaxTargetRange
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<WeaponConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint PresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ProjectileConfig Projectile
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public LabelFilter TargetFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static WeaponConfig() { }

	[DebuggerNonUserCode]
	public WeaponConfig() { }

	[DebuggerNonUserCode]
	public WeaponConfig(WeaponConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override WeaponConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(WeaponConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public OptionalInt64 get_MaxTargetRange() { }

	public static MessageParser<WeaponConfig> get_Parser() { }

	public uint get_PresentationLabel() { }

	public ProjectileConfig get_Projectile() { }

	public LabelFilter get_TargetFilter() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(WeaponConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_MaxTargetRange(OptionalInt64 value) { }

	public void set_PresentationLabel(uint value) { }

	public void set_Projectile(ProjectileConfig value) { }

	public void set_TargetFilter(LabelFilter value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

