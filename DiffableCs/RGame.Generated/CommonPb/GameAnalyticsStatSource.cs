namespace CommonPb;

public sealed class GameAnalyticsStatSource : IMessage<GameAnalyticsStatSource>, IMessage, IEquatable<GameAnalyticsStatSource>, IDeepCloneable<GameAnalyticsStatSource>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameAnalyticsStatSource <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<GameAnalyticsStatSource> _parser; //Field offset: 0x0
	public const int StatFieldNumber = 1; //Field offset: 0x0
	public const int ValueFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameAnalyticsStat stat_; //Field offset: 0x18
	private ulong value_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameAnalyticsStatSource> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public GameAnalyticsStat Stat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ulong Value
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static GameAnalyticsStatSource() { }

	[DebuggerNonUserCode]
	public GameAnalyticsStatSource() { }

	[DebuggerNonUserCode]
	public GameAnalyticsStatSource(GameAnalyticsStatSource other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameAnalyticsStatSource Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameAnalyticsStatSource other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GameAnalyticsStatSource> get_Parser() { }

	public GameAnalyticsStat get_Stat() { }

	public ulong get_Value() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameAnalyticsStatSource other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Stat(GameAnalyticsStat value) { }

	public void set_Value(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

