namespace CommonPb;

public sealed class WeeklyQuestsManagementConfig : IMessage<WeeklyQuestsManagementConfig>, IMessage, IEquatable<WeeklyQuestsManagementConfig>, IDeepCloneable<WeeklyQuestsManagementConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WeeklyQuestsManagementConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<WeeklyQuestsManagementConfig> _parser; //Field offset: 0x0
	public const int WeeklyQuestsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<WeeklyQuestsConfig> _repeated_weeklyQuests_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<WeeklyQuestsConfig> weeklyQuests_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<WeeklyQuestsManagementConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeeklyQuestsConfig> WeeklyQuests
	{
		 get { } //Length: 5
	}

	private static WeeklyQuestsManagementConfig() { }

	[DebuggerNonUserCode]
	public WeeklyQuestsManagementConfig() { }

	[DebuggerNonUserCode]
	public WeeklyQuestsManagementConfig(WeeklyQuestsManagementConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override WeeklyQuestsManagementConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(WeeklyQuestsManagementConfig other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<WeeklyQuestsManagementConfig> get_Parser() { }

	public RepeatedField<WeeklyQuestsConfig> get_WeeklyQuests() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(WeeklyQuestsManagementConfig other) { }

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

