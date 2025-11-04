namespace ExternalPb;

public sealed class MURGetSurveyStatusResponse : IMessage<MURGetSurveyStatusResponse>, IMessage, IEquatable<MURGetSurveyStatusResponse>, IDeepCloneable<MURGetSurveyStatusResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MURGetSurveyStatusResponse <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<MURGetSurveyStatusResponse> _parser; //Field offset: 0x0
	public const int SurveyCompleteFieldNumber = 1; //Field offset: 0x0
	public const int UnixTimeSecondsFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool surveyComplete_; //Field offset: 0x18
	private long unixTimeSeconds_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<MURGetSurveyStatusResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool SurveyComplete
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long UnixTimeSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static MURGetSurveyStatusResponse() { }

	[DebuggerNonUserCode]
	public MURGetSurveyStatusResponse() { }

	[DebuggerNonUserCode]
	public MURGetSurveyStatusResponse(MURGetSurveyStatusResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MURGetSurveyStatusResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MURGetSurveyStatusResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<MURGetSurveyStatusResponse> get_Parser() { }

	public bool get_SurveyComplete() { }

	public long get_UnixTimeSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MURGetSurveyStatusResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SurveyComplete(bool value) { }

	public void set_UnixTimeSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

