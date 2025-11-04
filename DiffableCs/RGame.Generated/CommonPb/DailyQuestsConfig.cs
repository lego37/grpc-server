namespace CommonPb;

public sealed class DailyQuestsConfig : IMessage<DailyQuestsConfig>, IMessage, IEquatable<DailyQuestsConfig>, IDeepCloneable<DailyQuestsConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DailyQuestsConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DailyQuestsConfig> _parser; //Field offset: 0x0
	public const int AbGroupsFieldNumber = 1; //Field offset: 0x0
	public const int UnixTimeStartSecondsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<ABTestingGroupQuestIds> _repeated_abGroups_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ABTestingGroupQuestIds> abGroups_; //Field offset: 0x18
	private long unixTimeStartSeconds_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<ABTestingGroupQuestIds> AbGroups
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DailyQuestsConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long UnixTimeStartSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DailyQuestsConfig() { }

	[DebuggerNonUserCode]
	public DailyQuestsConfig() { }

	[DebuggerNonUserCode]
	public DailyQuestsConfig(DailyQuestsConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DailyQuestsConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DailyQuestsConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<ABTestingGroupQuestIds> get_AbGroups() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DailyQuestsConfig> get_Parser() { }

	public long get_UnixTimeStartSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DailyQuestsConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_UnixTimeStartSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

