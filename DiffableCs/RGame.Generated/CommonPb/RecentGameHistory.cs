namespace CommonPb;

public sealed class RecentGameHistory : IMessage<RecentGameHistory>, IMessage, IEquatable<RecentGameHistory>, IDeepCloneable<RecentGameHistory>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RecentGameHistory <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<RecentGameHistory> _parser; //Field offset: 0x0
	public const int RecentGamesFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<GamePlayedRecord> _repeated_recentGames_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<GamePlayedRecord> recentGames_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<RecentGameHistory> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<GamePlayedRecord> RecentGames
	{
		 get { } //Length: 5
	}

	private static RecentGameHistory() { }

	[DebuggerNonUserCode]
	public RecentGameHistory() { }

	[DebuggerNonUserCode]
	public RecentGameHistory(RecentGameHistory other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override RecentGameHistory Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(RecentGameHistory other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<RecentGameHistory> get_Parser() { }

	public RepeatedField<GamePlayedRecord> get_RecentGames() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RecentGameHistory other) { }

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

