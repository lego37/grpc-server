namespace FrontPb;

public sealed class DebugSetMatchmakingRatingCommand : IMessage<DebugSetMatchmakingRatingCommand>, IMessage, IEquatable<DebugSetMatchmakingRatingCommand>, IDeepCloneable<DebugSetMatchmakingRatingCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugSetMatchmakingRatingCommand <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<DebugSetMatchmakingRatingCommand> _parser; //Field offset: 0x0
	public const int GameModeFieldNumber = 1; //Field offset: 0x0
	public const int MmrFieldNumber = 2; //Field offset: 0x0
	public const int VarianceFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameMode gameMode_; //Field offset: 0x18
	private double mmr_; //Field offset: 0x20
	private double variance_; //Field offset: 0x28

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
	public double Mmr
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugSetMatchmakingRatingCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public double Variance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static DebugSetMatchmakingRatingCommand() { }

	[DebuggerNonUserCode]
	public DebugSetMatchmakingRatingCommand() { }

	[DebuggerNonUserCode]
	public DebugSetMatchmakingRatingCommand(DebugSetMatchmakingRatingCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugSetMatchmakingRatingCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugSetMatchmakingRatingCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameMode get_GameMode() { }

	public double get_Mmr() { }

	public static MessageParser<DebugSetMatchmakingRatingCommand> get_Parser() { }

	public double get_Variance() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugSetMatchmakingRatingCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameMode(GameMode value) { }

	public void set_Mmr(double value) { }

	public void set_Variance(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

