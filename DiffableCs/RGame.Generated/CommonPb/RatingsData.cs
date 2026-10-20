namespace CommonPb;

public sealed class RatingsData : IMessage<RatingsData>, IMessage, IEquatable<RatingsData>, IDeepCloneable<RatingsData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RatingsData <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<RatingsData> _parser; //Field offset: 0x0
	public const int Rating1V1FieldNumber = 1; //Field offset: 0x0
	public const int Rating2V2FieldNumber = 2; //Field offset: 0x0
	public const int Rating2VAIFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MatchmakingRating rating1V1_; //Field offset: 0x18
	private MatchmakingRating rating2V2_; //Field offset: 0x20
	private MatchmakingRating rating2VAI_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<RatingsData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public MatchmakingRating Rating1V1
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public MatchmakingRating Rating2V2
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public MatchmakingRating Rating2VAI
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static RatingsData() { }

	[DebuggerNonUserCode]
	public RatingsData() { }

	[DebuggerNonUserCode]
	public RatingsData(RatingsData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override RatingsData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(RatingsData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<RatingsData> get_Parser() { }

	public MatchmakingRating get_Rating1V1() { }

	public MatchmakingRating get_Rating2V2() { }

	public MatchmakingRating get_Rating2VAI() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RatingsData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Rating1V1(MatchmakingRating value) { }

	public void set_Rating2V2(MatchmakingRating value) { }

	public void set_Rating2VAI(MatchmakingRating value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

