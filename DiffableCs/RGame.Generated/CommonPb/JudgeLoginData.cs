namespace CommonPb;

public sealed class JudgeLoginData : IMessage<JudgeLoginData>, IMessage, IEquatable<JudgeLoginData>, IDeepCloneable<JudgeLoginData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal JudgeLoginData <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<JudgeLoginData> _parser; //Field offset: 0x0
	public const int InstructionsFieldNumber = 1; //Field offset: 0x0
	public const int AisCountryFieldNumber = 2; //Field offset: 0x0
	public const int IsAdultFieldNumber = 3; //Field offset: 0x0
	public const int GameTrackingReportFieldNumber = 4; //Field offset: 0x0
	public const int EnabledConfigFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<AIS_Instructions> _repeated_instructions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<AIS_Instructions> instructions_; //Field offset: 0x18
	private string aisCountry_; //Field offset: 0x20
	private bool isAdult_; //Field offset: 0x28
	private AIS_GameTrackingReport gameTrackingReport_; //Field offset: 0x30
	private AIS_EnabledConf enabledConfig_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public string AisCountry
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public AIS_EnabledConf EnabledConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public AIS_GameTrackingReport GameTrackingReport
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<AIS_Instructions> Instructions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool IsAdult
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<JudgeLoginData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static JudgeLoginData() { }

	[DebuggerNonUserCode]
	public JudgeLoginData() { }

	[DebuggerNonUserCode]
	public JudgeLoginData(JudgeLoginData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override JudgeLoginData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(JudgeLoginData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_AisCountry() { }

	public static MessageDescriptor get_Descriptor() { }

	public AIS_EnabledConf get_EnabledConfig() { }

	public AIS_GameTrackingReport get_GameTrackingReport() { }

	public RepeatedField<AIS_Instructions> get_Instructions() { }

	public bool get_IsAdult() { }

	public static MessageParser<JudgeLoginData> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(JudgeLoginData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AisCountry(string value) { }

	public void set_EnabledConfig(AIS_EnabledConf value) { }

	public void set_GameTrackingReport(AIS_GameTrackingReport value) { }

	public void set_IsAdult(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

