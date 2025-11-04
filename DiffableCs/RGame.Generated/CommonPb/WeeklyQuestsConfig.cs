namespace CommonPb;

public sealed class WeeklyQuestsConfig : IMessage<WeeklyQuestsConfig>, IMessage, IEquatable<WeeklyQuestsConfig>, IDeepCloneable<WeeklyQuestsConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WeeklyQuestsConfig <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<WeeklyQuestsConfig> _parser; //Field offset: 0x0
	public const int AbGroupsFieldNumber = 1; //Field offset: 0x0
	public const int UnixTimeStartSecondsFieldNumber = 2; //Field offset: 0x0
	public const int WeeklyIdFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<ABTestingGroupQuestIds> _repeated_abGroups_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ABTestingGroupQuestIds> abGroups_; //Field offset: 0x18
	private long unixTimeStartSeconds_; //Field offset: 0x20
	private uint weeklyId_; //Field offset: 0x28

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
	public static MessageParser<WeeklyQuestsConfig> Parser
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

	[DebuggerNonUserCode]
	public uint WeeklyId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static WeeklyQuestsConfig() { }

	[DebuggerNonUserCode]
	public WeeklyQuestsConfig() { }

	[DebuggerNonUserCode]
	public WeeklyQuestsConfig(WeeklyQuestsConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override WeeklyQuestsConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(WeeklyQuestsConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<ABTestingGroupQuestIds> get_AbGroups() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<WeeklyQuestsConfig> get_Parser() { }

	public long get_UnixTimeStartSeconds() { }

	public uint get_WeeklyId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(WeeklyQuestsConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_UnixTimeStartSeconds(long value) { }

	public void set_WeeklyId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

