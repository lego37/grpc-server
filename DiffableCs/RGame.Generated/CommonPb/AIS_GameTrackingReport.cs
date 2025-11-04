namespace CommonPb;

public sealed class AIS_GameTrackingReport : IMessage<AIS_GameTrackingReport>, IMessage, IEquatable<AIS_GameTrackingReport>, IDeepCloneable<AIS_GameTrackingReport>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIS_GameTrackingReport <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<AIS_GameTrackingReport> _parser; //Field offset: 0x0
	public const int TotalPlaySecondsFieldNumber = 1; //Field offset: 0x0
	public const int TotalRechargeFieldNumber = 2; //Field offset: 0x0
	public const int StartTimeFieldNumber = 3; //Field offset: 0x0
	public const int EndTimeFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long totalPlaySeconds_; //Field offset: 0x18
	private long totalRecharge_; //Field offset: 0x20
	private long startTime_; //Field offset: 0x28
	private long endTime_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIS_GameTrackingReport> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long TotalPlaySeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long TotalRecharge
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static AIS_GameTrackingReport() { }

	[DebuggerNonUserCode]
	public AIS_GameTrackingReport() { }

	[DebuggerNonUserCode]
	public AIS_GameTrackingReport(AIS_GameTrackingReport other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIS_GameTrackingReport Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIS_GameTrackingReport other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_EndTime() { }

	public static MessageParser<AIS_GameTrackingReport> get_Parser() { }

	public long get_StartTime() { }

	public long get_TotalPlaySeconds() { }

	public long get_TotalRecharge() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIS_GameTrackingReport other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_EndTime(long value) { }

	public void set_StartTime(long value) { }

	public void set_TotalPlaySeconds(long value) { }

	public void set_TotalRecharge(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

