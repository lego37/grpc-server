namespace CommonPb;

public sealed class MatchmakingContext : IMessage<MatchmakingContext>, IMessage, IEquatable<MatchmakingContext>, IDeepCloneable<MatchmakingContext>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingContext <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<MatchmakingContext> _parser; //Field offset: 0x0
	public const int AiPlayersFieldNumber = 1; //Field offset: 0x0
	public const int PlayersFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<AIPlayerMatchmakingContext> _repeated_aiPlayers_codec; //Field offset: 0x8
	private static readonly FieldCodec<PlayerMatchmakingContext> _repeated_players_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<AIPlayerMatchmakingContext> aiPlayers_; //Field offset: 0x18
	private readonly RepeatedField<PlayerMatchmakingContext> players_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<AIPlayerMatchmakingContext> AiPlayers
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingContext> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayerMatchmakingContext> Players
	{
		 get { } //Length: 5
	}

	private static MatchmakingContext() { }

	[DebuggerNonUserCode]
	public MatchmakingContext() { }

	[DebuggerNonUserCode]
	public MatchmakingContext(MatchmakingContext other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingContext Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingContext other) { }

	public RepeatedField<AIPlayerMatchmakingContext> get_AiPlayers() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<MatchmakingContext> get_Parser() { }

	public RepeatedField<PlayerMatchmakingContext> get_Players() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingContext other) { }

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

