namespace GamePb;

public sealed class OutOfCombatUpgrade : IMessage<OutOfCombatUpgrade>, IMessage, IEquatable<OutOfCombatUpgrade>, IDeepCloneable<OutOfCombatUpgrade>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal OutOfCombatUpgrade <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<OutOfCombatUpgrade> _parser; //Field offset: 0x0
	public const int PrerequisiteFieldNumber = 1; //Field offset: 0x0
	public const int ModifierKeyFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Prerequisite prerequisite_; //Field offset: 0x18
	private uint modifierKey_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint ModifierKey
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<OutOfCombatUpgrade> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Prerequisite Prerequisite
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static OutOfCombatUpgrade() { }

	[DebuggerNonUserCode]
	public OutOfCombatUpgrade() { }

	[DebuggerNonUserCode]
	public OutOfCombatUpgrade(OutOfCombatUpgrade other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override OutOfCombatUpgrade Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(OutOfCombatUpgrade other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_ModifierKey() { }

	public static MessageParser<OutOfCombatUpgrade> get_Parser() { }

	public Prerequisite get_Prerequisite() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(OutOfCombatUpgrade other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ModifierKey(uint value) { }

	public void set_Prerequisite(Prerequisite value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

