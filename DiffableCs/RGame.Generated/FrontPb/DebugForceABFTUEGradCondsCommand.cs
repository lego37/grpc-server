namespace FrontPb;

public sealed class DebugForceABFTUEGradCondsCommand : IMessage<DebugForceABFTUEGradCondsCommand>, IMessage, IEquatable<DebugForceABFTUEGradCondsCommand>, IDeepCloneable<DebugForceABFTUEGradCondsCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceABFTUEGradCondsCommand <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<DebugForceABFTUEGradCondsCommand> _parser; //Field offset: 0x0
	public const int RankedGamesFieldNumber = 1; //Field offset: 0x0
	public const int TotalGamesFieldNumber = 2; //Field offset: 0x0
	public const int ExternalRatingFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long rankedGames_; //Field offset: 0x18
	private long totalGames_; //Field offset: 0x20
	private int externalRating_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ExternalRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceABFTUEGradCondsCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long RankedGames
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long TotalGames
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DebugForceABFTUEGradCondsCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABFTUEGradCondsCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABFTUEGradCondsCommand(DebugForceABFTUEGradCondsCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceABFTUEGradCondsCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceABFTUEGradCondsCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ExternalRating() { }

	public static MessageParser<DebugForceABFTUEGradCondsCommand> get_Parser() { }

	public long get_RankedGames() { }

	public long get_TotalGames() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceABFTUEGradCondsCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ExternalRating(int value) { }

	public void set_RankedGames(long value) { }

	public void set_TotalGames(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

