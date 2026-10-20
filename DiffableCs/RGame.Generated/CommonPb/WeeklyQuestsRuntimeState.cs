namespace CommonPb;

public sealed class WeeklyQuestsRuntimeState : IMessage<WeeklyQuestsRuntimeState>, IMessage, IEquatable<WeeklyQuestsRuntimeState>, IDeepCloneable<WeeklyQuestsRuntimeState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WeeklyQuestsRuntimeState <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<WeeklyQuestsRuntimeState> _parser; //Field offset: 0x0
	public const int QuestsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<QuestRuntimeState> _repeated_quests_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<QuestRuntimeState> quests_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<WeeklyQuestsRuntimeState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<QuestRuntimeState> Quests
	{
		 get { } //Length: 5
	}

	private static WeeklyQuestsRuntimeState() { }

	[DebuggerNonUserCode]
	public WeeklyQuestsRuntimeState() { }

	[DebuggerNonUserCode]
	public WeeklyQuestsRuntimeState(WeeklyQuestsRuntimeState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override WeeklyQuestsRuntimeState Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(WeeklyQuestsRuntimeState other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<WeeklyQuestsRuntimeState> get_Parser() { }

	public RepeatedField<QuestRuntimeState> get_Quests() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(WeeklyQuestsRuntimeState other) { }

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

