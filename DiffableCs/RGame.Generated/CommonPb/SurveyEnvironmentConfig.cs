namespace CommonPb;

public sealed class SurveyEnvironmentConfig : IMessage<SurveyEnvironmentConfig>, IMessage, IEquatable<SurveyEnvironmentConfig>, IDeepCloneable<SurveyEnvironmentConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SurveyEnvironmentConfig <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<SurveyEnvironmentConfig> _parser; //Field offset: 0x0
	public const int GamesWonBeforeShowingFirstSurveyRpbFieldNumber = 7; //Field offset: 0x0
	public const int GamesWonBeforeShowingFirstSurveyFieldNumber = 6; //Field offset: 0x0
	public const int DaysBetweenSurveysFieldNumber = 5; //Field offset: 0x0
	public const int DaysBeforeSurvey1BShownFieldNumber = 8; //Field offset: 0x0
	public const int Survey2FieldNumber = 3; //Field offset: 0x0
	public const int Survey3FieldNumber = 4; //Field offset: 0x0
	public const int Survey1BFieldNumber = 2; //Field offset: 0x0
	public const int Survey1AFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SurveyConfig survey1A_; //Field offset: 0x18
	private SurveyConfig survey1B_; //Field offset: 0x20
	private SurveyConfig survey2_; //Field offset: 0x28
	private SurveyConfig survey3_; //Field offset: 0x30
	private long daysBetweenSurveys_; //Field offset: 0x38
	private ulong gamesWonBeforeShowingFirstSurvey_; //Field offset: 0x40
	private ulong gamesWonBeforeShowingFirstSurveyRpb_; //Field offset: 0x48
	private long daysBeforeSurvey1BShown_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public long DaysBeforeSurvey1BShown
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long DaysBetweenSurveys
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ulong GamesWonBeforeShowingFirstSurvey
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong GamesWonBeforeShowingFirstSurveyRpb
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<SurveyEnvironmentConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SurveyConfig Survey1A
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SurveyConfig Survey1B
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SurveyConfig Survey2
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SurveyConfig Survey3
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SurveyEnvironmentConfig() { }

	[DebuggerNonUserCode]
	public SurveyEnvironmentConfig() { }

	[DebuggerNonUserCode]
	public SurveyEnvironmentConfig(SurveyEnvironmentConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SurveyEnvironmentConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SurveyEnvironmentConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public long get_DaysBeforeSurvey1BShown() { }

	public long get_DaysBetweenSurveys() { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_GamesWonBeforeShowingFirstSurvey() { }

	public ulong get_GamesWonBeforeShowingFirstSurveyRpb() { }

	public static MessageParser<SurveyEnvironmentConfig> get_Parser() { }

	public SurveyConfig get_Survey1A() { }

	public SurveyConfig get_Survey1B() { }

	public SurveyConfig get_Survey2() { }

	public SurveyConfig get_Survey3() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SurveyEnvironmentConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DaysBeforeSurvey1BShown(long value) { }

	public void set_DaysBetweenSurveys(long value) { }

	public void set_GamesWonBeforeShowingFirstSurvey(ulong value) { }

	public void set_GamesWonBeforeShowingFirstSurveyRpb(ulong value) { }

	public void set_Survey1A(SurveyConfig value) { }

	public void set_Survey1B(SurveyConfig value) { }

	public void set_Survey2(SurveyConfig value) { }

	public void set_Survey3(SurveyConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

