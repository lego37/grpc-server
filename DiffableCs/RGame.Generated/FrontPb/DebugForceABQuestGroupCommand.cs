namespace FrontPb;

public sealed class DebugForceABQuestGroupCommand : IMessage<DebugForceABQuestGroupCommand>, IMessage, IEquatable<DebugForceABQuestGroupCommand>, IDeepCloneable<DebugForceABQuestGroupCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceABQuestGroupCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugForceABQuestGroupCommand> _parser; //Field offset: 0x0
	public const int QuestGroupFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long questGroup_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceABQuestGroupCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long QuestGroup
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DebugForceABQuestGroupCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABQuestGroupCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABQuestGroupCommand(DebugForceABQuestGroupCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceABQuestGroupCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceABQuestGroupCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugForceABQuestGroupCommand> get_Parser() { }

	public long get_QuestGroup() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceABQuestGroupCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_QuestGroup(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

