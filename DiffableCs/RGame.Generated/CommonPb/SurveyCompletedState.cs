namespace CommonPb;

public sealed class SurveyCompletedState : IMessage<SurveyCompletedState>, IMessage, IEquatable<SurveyCompletedState>, IDeepCloneable<SurveyCompletedState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SurveyCompletedState <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<SurveyCompletedState> _parser; //Field offset: 0x0
	public const int SurveyIdFieldNumber = 1; //Field offset: 0x0
	public const int SurveyLinkFieldNumber = 2; //Field offset: 0x0
	public const int UnixTimeSecondsFieldNumber = 3; //Field offset: 0x0
	public const int CompletedFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string surveyId_; //Field offset: 0x18
	private string surveyLink_; //Field offset: 0x20
	private long unixTimeSeconds_; //Field offset: 0x28
	private bool completed_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public bool Completed
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SurveyCompletedState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SurveyId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SurveyLink
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public long UnixTimeSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static SurveyCompletedState() { }

	[DebuggerNonUserCode]
	public SurveyCompletedState() { }

	[DebuggerNonUserCode]
	public SurveyCompletedState(SurveyCompletedState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SurveyCompletedState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SurveyCompletedState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_Completed() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SurveyCompletedState> get_Parser() { }

	public string get_SurveyId() { }

	public string get_SurveyLink() { }

	public long get_UnixTimeSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SurveyCompletedState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Completed(bool value) { }

	public void set_SurveyId(string value) { }

	public void set_SurveyLink(string value) { }

	public void set_UnixTimeSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

