namespace RewardPb;

public sealed class ServiceEventRequest : IMessage<ServiceEventRequest>, IMessage, IEquatable<ServiceEventRequest>, IDeepCloneable<ServiceEventRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServiceEventRequest <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<ServiceEventRequest> _parser; //Field offset: 0x0
	public const int ForceDailyLoginRewardGrantFieldNumber = 7; //Field offset: 0x0
	public const int TimeRequestWasInitiatedUnixMicrosecondsFieldNumber = 6; //Field offset: 0x0
	public const int ForceDailyGrantQuestsCountFieldNumber = 5; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 8; //Field offset: 0x0
	public const int RegionFieldNumber = 3; //Field offset: 0x0
	public const int TimeTravelServerTimeUnixSecondsFieldNumber = 4; //Field offset: 0x0
	public const int FrontHandleFieldNumber = 2; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private ServiceHandle frontHandle_; //Field offset: 0x20
	private Region region_; //Field offset: 0x28
	private long timeTravelServerTimeUnixSeconds_; //Field offset: 0x30
	private int forceDailyGrantQuestsCount_; //Field offset: 0x38
	private long timeRequestWasInitiatedUnixMicroseconds_; //Field offset: 0x40
	private bool forceDailyLoginRewardGrant_; //Field offset: 0x48
	private BICommonFields biCommonFields_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public BICommonFields BiCommonFields
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ForceDailyGrantQuestsCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool ForceDailyLoginRewardGrant
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ServiceHandle FrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ServiceEventRequest> Parser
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
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long TimeRequestWasInitiatedUnixMicroseconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long TimeTravelServerTimeUnixSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static ServiceEventRequest() { }

	[DebuggerNonUserCode]
	public ServiceEventRequest() { }

	[DebuggerNonUserCode]
	public ServiceEventRequest(ServiceEventRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ServiceEventRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ServiceEventRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BICommonFields get_BiCommonFields() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ForceDailyGrantQuestsCount() { }

	public bool get_ForceDailyLoginRewardGrant() { }

	public ServiceHandle get_FrontHandle() { }

	public static MessageParser<ServiceEventRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public Region get_Region() { }

	public long get_TimeRequestWasInitiatedUnixMicroseconds() { }

	public long get_TimeTravelServerTimeUnixSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ServiceEventRequest other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_ForceDailyGrantQuestsCount(int value) { }

	public void set_ForceDailyLoginRewardGrant(bool value) { }

	public void set_FrontHandle(ServiceHandle value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_Region(Region value) { }

	public void set_TimeRequestWasInitiatedUnixMicroseconds(long value) { }

	public void set_TimeTravelServerTimeUnixSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

