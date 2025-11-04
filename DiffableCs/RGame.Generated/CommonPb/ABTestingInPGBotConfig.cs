namespace CommonPb;

public sealed class ABTestingInPGBotConfig : IMessage<ABTestingInPGBotConfig>, IMessage, IEquatable<ABTestingInPGBotConfig>, IDeepCloneable<ABTestingInPGBotConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABTestingInPGBotConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ABTestingInPGBotConfig> _parser; //Field offset: 0x0
	public const int DifficultyConfigGroupsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABTestingBotDifficultyConfigGroup> _repeated_difficultyConfigGroups_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ABTestingBotDifficultyConfigGroup> difficultyConfigGroups_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABTestingBotDifficultyConfigGroup> DifficultyConfigGroups
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABTestingInPGBotConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ABTestingInPGBotConfig() { }

	[DebuggerNonUserCode]
	public ABTestingInPGBotConfig() { }

	[DebuggerNonUserCode]
	public ABTestingInPGBotConfig(ABTestingInPGBotConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABTestingInPGBotConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ABTestingInPGBotConfig other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ABTestingBotDifficultyConfigGroup> get_DifficultyConfigGroups() { }

	public static MessageParser<ABTestingInPGBotConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABTestingInPGBotConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

