namespace CommonPb;

public sealed class ABTestingBotDifficultyConfigGroup : IMessage<ABTestingBotDifficultyConfigGroup>, IMessage, IEquatable<ABTestingBotDifficultyConfigGroup>, IDeepCloneable<ABTestingBotDifficultyConfigGroup>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABTestingBotDifficultyConfigGroup <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ABTestingBotDifficultyConfigGroup> _parser; //Field offset: 0x0
	public const int DifficultyAdjustmentsByGameModeFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABTestingPGBotDifficultyAdjustmentByGameMode> _repeated_difficultyAdjustmentsByGameMode_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ABTestingPGBotDifficultyAdjustmentByGameMode> difficultyAdjustmentsByGameMode_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABTestingPGBotDifficultyAdjustmentByGameMode> DifficultyAdjustmentsByGameMode
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABTestingBotDifficultyConfigGroup> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ABTestingBotDifficultyConfigGroup() { }

	[DebuggerNonUserCode]
	public ABTestingBotDifficultyConfigGroup() { }

	[DebuggerNonUserCode]
	public ABTestingBotDifficultyConfigGroup(ABTestingBotDifficultyConfigGroup other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABTestingBotDifficultyConfigGroup Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ABTestingBotDifficultyConfigGroup other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ABTestingPGBotDifficultyAdjustmentByGameMode> get_DifficultyAdjustmentsByGameMode() { }

	public static MessageParser<ABTestingBotDifficultyConfigGroup> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABTestingBotDifficultyConfigGroup other) { }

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

