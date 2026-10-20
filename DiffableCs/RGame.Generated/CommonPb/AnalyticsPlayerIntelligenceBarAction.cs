namespace CommonPb;

public sealed class AnalyticsPlayerIntelligenceBarAction : IMessage<AnalyticsPlayerIntelligenceBarAction>, IMessage, IEquatable<AnalyticsPlayerIntelligenceBarAction>, IDeepCloneable<AnalyticsPlayerIntelligenceBarAction>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AnalyticsPlayerIntelligenceBarAction <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AnalyticsPlayerIntelligenceBarAction> _parser; //Field offset: 0x0
	public const int IActionTypeFieldNumber = 1; //Field offset: 0x0
	public const int ATimeFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<Int64> _repeated_aTime_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private IntelligenceBarAction iActionType_; //Field offset: 0x18
	private readonly RepeatedField<Int64> aTime_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<Int64> ATime
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public IntelligenceBarAction IActionType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<AnalyticsPlayerIntelligenceBarAction> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AnalyticsPlayerIntelligenceBarAction() { }

	[DebuggerNonUserCode]
	public AnalyticsPlayerIntelligenceBarAction() { }

	[DebuggerNonUserCode]
	public AnalyticsPlayerIntelligenceBarAction(AnalyticsPlayerIntelligenceBarAction other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AnalyticsPlayerIntelligenceBarAction Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AnalyticsPlayerIntelligenceBarAction other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<Int64> get_ATime() { }

	public static MessageDescriptor get_Descriptor() { }

	public IntelligenceBarAction get_IActionType() { }

	public static MessageParser<AnalyticsPlayerIntelligenceBarAction> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AnalyticsPlayerIntelligenceBarAction other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IActionType(IntelligenceBarAction value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

