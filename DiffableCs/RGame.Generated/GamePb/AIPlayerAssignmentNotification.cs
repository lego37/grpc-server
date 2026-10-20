namespace GamePb;

public sealed class AIPlayerAssignmentNotification : IMessage<AIPlayerAssignmentNotification>, IMessage, IEquatable<AIPlayerAssignmentNotification>, IDeepCloneable<AIPlayerAssignmentNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIPlayerAssignmentNotification <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<AIPlayerAssignmentNotification> _parser; //Field offset: 0x0
	public const int AiPlayerGameHandleFieldNumber = 1; //Field offset: 0x0
	public const int ArmyIdFieldNumber = 2; //Field offset: 0x0
	public const int SequenceIdFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerGameHandle aiPlayerGameHandle_; //Field offset: 0x18
	private uint armyId_; //Field offset: 0x20
	private uint sequenceId_; //Field offset: 0x24

	[DebuggerNonUserCode]
	public PlayerGameHandle AiPlayerGameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint ArmyId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIPlayerAssignmentNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint SequenceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static AIPlayerAssignmentNotification() { }

	[DebuggerNonUserCode]
	public AIPlayerAssignmentNotification() { }

	[DebuggerNonUserCode]
	public AIPlayerAssignmentNotification(AIPlayerAssignmentNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIPlayerAssignmentNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIPlayerAssignmentNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public PlayerGameHandle get_AiPlayerGameHandle() { }

	public uint get_ArmyId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AIPlayerAssignmentNotification> get_Parser() { }

	public uint get_SequenceId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIPlayerAssignmentNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiPlayerGameHandle(PlayerGameHandle value) { }

	public void set_ArmyId(uint value) { }

	public void set_SequenceId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

