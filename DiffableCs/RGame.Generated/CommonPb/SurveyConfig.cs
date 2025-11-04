namespace CommonPb;

public sealed class SurveyConfig : IMessage<SurveyConfig>, IMessage, IEquatable<SurveyConfig>, IDeepCloneable<SurveyConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SurveyConfig <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<SurveyConfig> _parser; //Field offset: 0x0
	public const int SurveyIdFieldNumber = 1; //Field offset: 0x0
	public const int SurveyUrlFieldNumber = 2; //Field offset: 0x0
	public const int SurveyNumberFieldNumber = 3; //Field offset: 0x0
	public const int SurveyCriteriaFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string surveyId_; //Field offset: 0x18
	private string surveyUrl_; //Field offset: 0x20
	private SurveyNumber surveyNumber_; //Field offset: 0x28
	private SurveyCriteria surveyCriteria_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SurveyConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SurveyCriteria SurveyCriteria
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public string SurveyId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public SurveyNumber SurveyNumber
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public string SurveyUrl
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static SurveyConfig() { }

	[DebuggerNonUserCode]
	public SurveyConfig() { }

	[DebuggerNonUserCode]
	public SurveyConfig(SurveyConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SurveyConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SurveyConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SurveyConfig> get_Parser() { }

	public SurveyCriteria get_SurveyCriteria() { }

	public string get_SurveyId() { }

	public SurveyNumber get_SurveyNumber() { }

	public string get_SurveyUrl() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SurveyConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SurveyCriteria(SurveyCriteria value) { }

	public void set_SurveyId(string value) { }

	public void set_SurveyNumber(SurveyNumber value) { }

	public void set_SurveyUrl(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

