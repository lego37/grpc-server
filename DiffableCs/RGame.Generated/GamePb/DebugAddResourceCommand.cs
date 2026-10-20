namespace GamePb;

public sealed class DebugAddResourceCommand : IMessage<DebugAddResourceCommand>, IMessage, IEquatable<DebugAddResourceCommand>, IDeepCloneable<DebugAddResourceCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugAddResourceCommand <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<DebugAddResourceCommand> _parser; //Field offset: 0x0
	public const int ArmyIdFieldNumber = 1; //Field offset: 0x0
	public const int PrimaryResourceFieldNumber = 2; //Field offset: 0x0
	public const int SecondaryResourceFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint armyId_; //Field offset: 0x18
	private int primaryResource_; //Field offset: 0x1C
	private int secondaryResource_; //Field offset: 0x20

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
	public static MessageParser<DebugAddResourceCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public int PrimaryResource
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int SecondaryResource
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static DebugAddResourceCommand() { }

	[DebuggerNonUserCode]
	public DebugAddResourceCommand() { }

	[DebuggerNonUserCode]
	public DebugAddResourceCommand(DebugAddResourceCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugAddResourceCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugAddResourceCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_ArmyId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugAddResourceCommand> get_Parser() { }

	public int get_PrimaryResource() { }

	public int get_SecondaryResource() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugAddResourceCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ArmyId(uint value) { }

	public void set_PrimaryResource(int value) { }

	public void set_SecondaryResource(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

