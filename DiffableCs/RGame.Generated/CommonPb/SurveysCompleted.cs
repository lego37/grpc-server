namespace CommonPb;

public sealed class SurveysCompleted : IMessage<SurveysCompleted>, IMessage, IEquatable<SurveysCompleted>, IDeepCloneable<SurveysCompleted>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SurveysCompleted <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<SurveysCompleted> _parser; //Field offset: 0x0
	public const int Survey1FieldNumber = 1; //Field offset: 0x0
	public const int Survey2FieldNumber = 2; //Field offset: 0x0
	public const int Survey3FieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SurveyCompletedState survey1_; //Field offset: 0x18
	private SurveyCompletedState survey2_; //Field offset: 0x20
	private SurveyCompletedState survey3_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SurveysCompleted> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SurveyCompletedState Survey1
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SurveyCompletedState Survey2
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SurveyCompletedState Survey3
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SurveysCompleted() { }

	[DebuggerNonUserCode]
	public SurveysCompleted() { }

	[DebuggerNonUserCode]
	public SurveysCompleted(SurveysCompleted other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SurveysCompleted Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SurveysCompleted other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SurveysCompleted> get_Parser() { }

	public SurveyCompletedState get_Survey1() { }

	public SurveyCompletedState get_Survey2() { }

	public SurveyCompletedState get_Survey3() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SurveysCompleted other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Survey1(SurveyCompletedState value) { }

	public void set_Survey2(SurveyCompletedState value) { }

	public void set_Survey3(SurveyCompletedState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

