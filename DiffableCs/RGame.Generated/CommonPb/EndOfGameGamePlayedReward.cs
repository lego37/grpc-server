namespace CommonPb;

public sealed class EndOfGameGamePlayedReward : IMessage<EndOfGameGamePlayedReward>, IMessage, IEquatable<EndOfGameGamePlayedReward>, IDeepCloneable<EndOfGameGamePlayedReward>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EndOfGameGamePlayedReward <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<EndOfGameGamePlayedReward> _parser; //Field offset: 0x0
	public const int GamePlayedRewardFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GamePlayedRecord gamePlayedReward_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GamePlayedRecord GamePlayedReward
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<EndOfGameGamePlayedReward> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static EndOfGameGamePlayedReward() { }

	[DebuggerNonUserCode]
	public EndOfGameGamePlayedReward() { }

	[DebuggerNonUserCode]
	public EndOfGameGamePlayedReward(EndOfGameGamePlayedReward other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EndOfGameGamePlayedReward Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(EndOfGameGamePlayedReward other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GamePlayedRecord get_GamePlayedReward() { }

	public static MessageParser<EndOfGameGamePlayedReward> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EndOfGameGamePlayedReward other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GamePlayedReward(GamePlayedRecord value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

