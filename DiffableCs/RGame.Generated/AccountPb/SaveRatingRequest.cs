namespace AccountPb;

public sealed class SaveRatingRequest : IMessage<SaveRatingRequest>, IMessage, IEquatable<SaveRatingRequest>, IDeepCloneable<SaveRatingRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SaveRatingRequest <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<SaveRatingRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int RatingFieldNumber = 2; //Field offset: 0x0
	public const int AiDifficultyLevelFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private MatchmakingRating rating_; //Field offset: 0x20
	private int aiDifficultyLevel_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public int AiDifficultyLevel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SaveRatingRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public MatchmakingRating Rating
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SaveRatingRequest() { }

	[DebuggerNonUserCode]
	public SaveRatingRequest() { }

	[DebuggerNonUserCode]
	public SaveRatingRequest(SaveRatingRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SaveRatingRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SaveRatingRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public int get_AiDifficultyLevel() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SaveRatingRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public MatchmakingRating get_Rating() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SaveRatingRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiDifficultyLevel(int value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_Rating(MatchmakingRating value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

