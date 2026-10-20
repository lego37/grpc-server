namespace CommonPb;

public sealed class GameAnalyticsStat : IMessage<GameAnalyticsStat>, IMessage, IEquatable<GameAnalyticsStat>, IDeepCloneable<GameAnalyticsStat>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameAnalyticsStat <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<GameAnalyticsStat> _parser; //Field offset: 0x0
	public const int StatTypeFieldNumber = 1; //Field offset: 0x0
	public const int SubIndexIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameAnalyticsStatType statType_; //Field offset: 0x18
	private uint subIndexId_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameAnalyticsStat> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public GameAnalyticsStatType StatType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint SubIndexId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static GameAnalyticsStat() { }

	[DebuggerNonUserCode]
	public GameAnalyticsStat() { }

	[DebuggerNonUserCode]
	public GameAnalyticsStat(GameAnalyticsStat other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameAnalyticsStat Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameAnalyticsStat other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GameAnalyticsStat> get_Parser() { }

	public GameAnalyticsStatType get_StatType() { }

	public uint get_SubIndexId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameAnalyticsStat other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_StatType(GameAnalyticsStatType value) { }

	public void set_SubIndexId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

