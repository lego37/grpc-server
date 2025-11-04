namespace GamePb;

public sealed class ArmyModifiers : IMessage<ArmyModifiers>, IMessage, IEquatable<ArmyModifiers>, IDeepCloneable<ArmyModifiers>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ArmyModifiers <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ArmyModifiers> _parser; //Field offset: 0x0
	public const int ResourcingMultiplierFieldNumber = 1; //Field offset: 0x0
	public const int ArmyBuffsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<ModifierConfig> _repeated_armyBuffs_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long resourcingMultiplier_; //Field offset: 0x18
	private readonly RepeatedField<ModifierConfig> armyBuffs_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<ModifierConfig> ArmyBuffs
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ArmyModifiers> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long ResourcingMultiplier
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static ArmyModifiers() { }

	[DebuggerNonUserCode]
	public ArmyModifiers() { }

	[DebuggerNonUserCode]
	public ArmyModifiers(ArmyModifiers other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ArmyModifiers Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ArmyModifiers other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<ModifierConfig> get_ArmyBuffs() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ArmyModifiers> get_Parser() { }

	public long get_ResourcingMultiplier() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ArmyModifiers other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ResourcingMultiplier(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

