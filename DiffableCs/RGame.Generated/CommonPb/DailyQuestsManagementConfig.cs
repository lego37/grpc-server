namespace CommonPb;

public sealed class DailyQuestsManagementConfig : IMessage<DailyQuestsManagementConfig>, IMessage, IEquatable<DailyQuestsManagementConfig>, IDeepCloneable<DailyQuestsManagementConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DailyQuestsManagementConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DailyQuestsManagementConfig> _parser; //Field offset: 0x0
	public const int DailyQuestsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<DailyQuestsConfig> _repeated_dailyQuests_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<DailyQuestsConfig> dailyQuests_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public RepeatedField<DailyQuestsConfig> DailyQuests
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DailyQuestsManagementConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DailyQuestsManagementConfig() { }

	[DebuggerNonUserCode]
	public DailyQuestsManagementConfig() { }

	[DebuggerNonUserCode]
	public DailyQuestsManagementConfig(DailyQuestsManagementConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DailyQuestsManagementConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DailyQuestsManagementConfig other) { }

	public RepeatedField<DailyQuestsConfig> get_DailyQuests() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DailyQuestsManagementConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DailyQuestsManagementConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

