namespace FrontPb;

public sealed class DebugClearMatchmakingRatingCommand : IMessage<DebugClearMatchmakingRatingCommand>, IMessage, IEquatable<DebugClearMatchmakingRatingCommand>, IDeepCloneable<DebugClearMatchmakingRatingCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugClearMatchmakingRatingCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugClearMatchmakingRatingCommand> _parser; //Field offset: 0x0
	public const int GameModeFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameMode gameMode_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugClearMatchmakingRatingCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugClearMatchmakingRatingCommand() { }

	[DebuggerNonUserCode]
	public DebugClearMatchmakingRatingCommand() { }

	[DebuggerNonUserCode]
	public DebugClearMatchmakingRatingCommand(DebugClearMatchmakingRatingCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugClearMatchmakingRatingCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugClearMatchmakingRatingCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameMode get_GameMode() { }

	public static MessageParser<DebugClearMatchmakingRatingCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugClearMatchmakingRatingCommand other) { }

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

