namespace CommonPb;

public sealed class PlayerMatchmakingContext : IMessage<PlayerMatchmakingContext>, IMessage, IEquatable<PlayerMatchmakingContext>, IDeepCloneable<PlayerMatchmakingContext>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerMatchmakingContext <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PlayerMatchmakingContext> _parser; //Field offset: 0x0
	public const int PlayerGameHandleFieldNumber = 1; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerGameHandle playerGameHandle_; //Field offset: 0x18
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABetterChoiceExperiment> Experiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerMatchmakingContext> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerGameHandle PlayerGameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PlayerMatchmakingContext() { }

	[DebuggerNonUserCode]
	public PlayerMatchmakingContext() { }

	[DebuggerNonUserCode]
	public PlayerMatchmakingContext(PlayerMatchmakingContext other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerMatchmakingContext Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerMatchmakingContext other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public static MessageParser<PlayerMatchmakingContext> get_Parser() { }

	public PlayerGameHandle get_PlayerGameHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerMatchmakingContext other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerGameHandle(PlayerGameHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

