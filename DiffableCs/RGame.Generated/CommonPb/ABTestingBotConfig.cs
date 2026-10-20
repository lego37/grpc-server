namespace CommonPb;

public sealed class ABTestingBotConfig : IMessage<ABTestingBotConfig>, IMessage, IEquatable<ABTestingBotConfig>, IDeepCloneable<ABTestingBotConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABTestingBotConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ABTestingBotConfig> _parser; //Field offset: 0x0
	public const int PostPgConfigFieldNumber = 1; //Field offset: 0x0
	public const int InPgConfigFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ABTestingPostPGBotConfig postPgConfig_; //Field offset: 0x18
	private ABTestingInPGBotConfig inPgConfig_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ABTestingInPGBotConfig InPgConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABTestingBotConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ABTestingPostPGBotConfig PostPgConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ABTestingBotConfig() { }

	[DebuggerNonUserCode]
	public ABTestingBotConfig() { }

	[DebuggerNonUserCode]
	public ABTestingBotConfig(ABTestingBotConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABTestingBotConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ABTestingBotConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public ABTestingInPGBotConfig get_InPgConfig() { }

	public static MessageParser<ABTestingBotConfig> get_Parser() { }

	public ABTestingPostPGBotConfig get_PostPgConfig() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABTestingBotConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_InPgConfig(ABTestingInPGBotConfig value) { }

	public void set_PostPgConfig(ABTestingPostPGBotConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

