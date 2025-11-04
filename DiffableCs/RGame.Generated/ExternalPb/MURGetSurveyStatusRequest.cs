namespace ExternalPb;

public sealed class MURGetSurveyStatusRequest : IMessage<MURGetSurveyStatusRequest>, IMessage, IEquatable<MURGetSurveyStatusRequest>, IDeepCloneable<MURGetSurveyStatusRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MURGetSurveyStatusRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<MURGetSurveyStatusRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int SurveyIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private string surveyId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<MURGetSurveyStatusRequest> Parser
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
	public string SurveyId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static MURGetSurveyStatusRequest() { }

	[DebuggerNonUserCode]
	public MURGetSurveyStatusRequest() { }

	[DebuggerNonUserCode]
	public MURGetSurveyStatusRequest(MURGetSurveyStatusRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MURGetSurveyStatusRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MURGetSurveyStatusRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<MURGetSurveyStatusRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public string get_SurveyId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MURGetSurveyStatusRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_SurveyId(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

