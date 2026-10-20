namespace GamePb;

public sealed class FundSourceComponent : IMessage<FundSourceComponent>, IMessage, IEquatable<FundSourceComponent>, IDeepCloneable<FundSourceComponent>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FundSourceComponent <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<FundSourceComponent> _parser; //Field offset: 0x0
	public const int PrimaryFundPerWorkerPerMinuteFieldNumber = 1; //Field offset: 0x0
	public const int SecondaryFundPerWorkerPerMinuteFieldNumber = 2; //Field offset: 0x0
	public const int TotalFundingTimePerWorkerFieldNumber = 3; //Field offset: 0x0
	public const int MaxWorkerCountFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long primaryFundPerWorkerPerMinute_; //Field offset: 0x18
	private long secondaryFundPerWorkerPerMinute_; //Field offset: 0x20
	private long totalFundingTimePerWorker_; //Field offset: 0x28
	private long maxWorkerCount_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long MaxWorkerCount
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<FundSourceComponent> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long PrimaryFundPerWorkerPerMinute
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long SecondaryFundPerWorkerPerMinute
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long TotalFundingTimePerWorker
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static FundSourceComponent() { }

	[DebuggerNonUserCode]
	public FundSourceComponent() { }

	[DebuggerNonUserCode]
	public FundSourceComponent(FundSourceComponent other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override FundSourceComponent Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(FundSourceComponent other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_MaxWorkerCount() { }

	public static MessageParser<FundSourceComponent> get_Parser() { }

	public long get_PrimaryFundPerWorkerPerMinute() { }

	public long get_SecondaryFundPerWorkerPerMinute() { }

	public long get_TotalFundingTimePerWorker() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(FundSourceComponent other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_MaxWorkerCount(long value) { }

	public void set_PrimaryFundPerWorkerPerMinute(long value) { }

	public void set_SecondaryFundPerWorkerPerMinute(long value) { }

	public void set_TotalFundingTimePerWorker(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

