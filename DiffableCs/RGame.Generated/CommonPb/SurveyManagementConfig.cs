namespace CommonPb;

public sealed class SurveyManagementConfig : IMessage<SurveyManagementConfig>, IMessage, IEquatable<SurveyManagementConfig>, IDeepCloneable<SurveyManagementConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SurveyManagementConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SurveyManagementConfig> _parser; //Field offset: 0x0
	public const int DevelopmentFieldNumber = 1; //Field offset: 0x0
	public const int ProductionFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SurveyEnvironmentConfig development_; //Field offset: 0x18
	private SurveyEnvironmentConfig production_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public SurveyEnvironmentConfig Development
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<SurveyManagementConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SurveyEnvironmentConfig Production
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SurveyManagementConfig() { }

	[DebuggerNonUserCode]
	public SurveyManagementConfig() { }

	[DebuggerNonUserCode]
	public SurveyManagementConfig(SurveyManagementConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SurveyManagementConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SurveyManagementConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public SurveyEnvironmentConfig get_Development() { }

	public static MessageParser<SurveyManagementConfig> get_Parser() { }

	public SurveyEnvironmentConfig get_Production() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SurveyManagementConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Development(SurveyEnvironmentConfig value) { }

	public void set_Production(SurveyEnvironmentConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

