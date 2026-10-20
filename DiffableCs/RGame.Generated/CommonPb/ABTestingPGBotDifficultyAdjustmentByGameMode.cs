namespace CommonPb;

public sealed class ABTestingPGBotDifficultyAdjustmentByGameMode : IMessage<ABTestingPGBotDifficultyAdjustmentByGameMode>, IMessage, IEquatable<ABTestingPGBotDifficultyAdjustmentByGameMode>, IDeepCloneable<ABTestingPGBotDifficultyAdjustmentByGameMode>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABTestingPGBotDifficultyAdjustmentByGameMode <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ABTestingPGBotDifficultyAdjustmentByGameMode> _parser; //Field offset: 0x0
	public const int GameModeFieldNumber = 1; //Field offset: 0x0
	public const int DifficultyAdjustmentsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<ABTestingBotDifficultyAdjustment> _repeated_difficultyAdjustments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameMode gameMode_; //Field offset: 0x18
	private readonly RepeatedField<ABTestingBotDifficultyAdjustment> difficultyAdjustments_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABTestingBotDifficultyAdjustment> DifficultyAdjustments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABTestingPGBotDifficultyAdjustmentByGameMode> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ABTestingPGBotDifficultyAdjustmentByGameMode() { }

	[DebuggerNonUserCode]
	public ABTestingPGBotDifficultyAdjustmentByGameMode() { }

	[DebuggerNonUserCode]
	public ABTestingPGBotDifficultyAdjustmentByGameMode(ABTestingPGBotDifficultyAdjustmentByGameMode other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABTestingPGBotDifficultyAdjustmentByGameMode Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ABTestingPGBotDifficultyAdjustmentByGameMode other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ABTestingBotDifficultyAdjustment> get_DifficultyAdjustments() { }

	public GameMode get_GameMode() { }

	public static MessageParser<ABTestingPGBotDifficultyAdjustmentByGameMode> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABTestingPGBotDifficultyAdjustmentByGameMode other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameMode(GameMode value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

