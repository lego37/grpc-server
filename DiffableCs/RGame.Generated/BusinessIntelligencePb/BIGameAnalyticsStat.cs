namespace BusinessIntelligencePb;

public sealed class BIGameAnalyticsStat : IMessage<BIGameAnalyticsStat>, IMessage, IEquatable<BIGameAnalyticsStat>, IDeepCloneable<BIGameAnalyticsStat>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BIGameAnalyticsStat <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<BIGameAnalyticsStat> _parser; //Field offset: 0x0
	public const int IStatFieldNumber = 1; //Field offset: 0x0
	public const int ISubIndexIdFieldNumber = 2; //Field offset: 0x0
	public const int NValueFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameAnalyticsStatType iStat_; //Field offset: 0x18
	private uint iSubIndexId_; //Field offset: 0x1C
	private ulong nValue_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameAnalyticsStatType IStat
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ISubIndexId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ulong NValue
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<BIGameAnalyticsStat> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static BIGameAnalyticsStat() { }

	[DebuggerNonUserCode]
	public BIGameAnalyticsStat() { }

	[DebuggerNonUserCode]
	public BIGameAnalyticsStat(BIGameAnalyticsStat other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BIGameAnalyticsStat Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BIGameAnalyticsStat other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameAnalyticsStatType get_IStat() { }

	public uint get_ISubIndexId() { }

	public ulong get_NValue() { }

	public static MessageParser<BIGameAnalyticsStat> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BIGameAnalyticsStat other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IStat(GameAnalyticsStatType value) { }

	public void set_ISubIndexId(uint value) { }

	public void set_NValue(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

