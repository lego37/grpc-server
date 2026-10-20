namespace CommonPb;

public sealed class ServiceEventInformation : IMessage<ServiceEventInformation>, IMessage, IEquatable<ServiceEventInformation>, IDeepCloneable<ServiceEventInformation>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServiceEventInformation <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<ServiceEventInformation> _parser; //Field offset: 0x0
	public const int NextDailyLoginRewardUnixTimeSecondsFieldNumber = 1; //Field offset: 0x0
	public const int NextDailyQuestsUnixTimeSecondsFieldNumber = 2; //Field offset: 0x0
	public const int NextSeasonalQuestsUnixTimeSecondsFieldNumber = 3; //Field offset: 0x0
	public const int SurveyConfigFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long nextDailyLoginRewardUnixTimeSeconds_; //Field offset: 0x18
	private long nextDailyQuestsUnixTimeSeconds_; //Field offset: 0x20
	private long nextSeasonalQuestsUnixTimeSeconds_; //Field offset: 0x28
	private SurveyConfig surveyConfig_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long NextDailyLoginRewardUnixTimeSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long NextDailyQuestsUnixTimeSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long NextSeasonalQuestsUnixTimeSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ServiceEventInformation> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SurveyConfig SurveyConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ServiceEventInformation() { }

	[DebuggerNonUserCode]
	public ServiceEventInformation() { }

	[DebuggerNonUserCode]
	public ServiceEventInformation(ServiceEventInformation other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ServiceEventInformation Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ServiceEventInformation other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_NextDailyLoginRewardUnixTimeSeconds() { }

	public long get_NextDailyQuestsUnixTimeSeconds() { }

	public long get_NextSeasonalQuestsUnixTimeSeconds() { }

	public static MessageParser<ServiceEventInformation> get_Parser() { }

	public SurveyConfig get_SurveyConfig() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ServiceEventInformation other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_NextDailyLoginRewardUnixTimeSeconds(long value) { }

	public void set_NextDailyQuestsUnixTimeSeconds(long value) { }

	public void set_NextSeasonalQuestsUnixTimeSeconds(long value) { }

	public void set_SurveyConfig(SurveyConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

