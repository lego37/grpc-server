namespace GamePb;

public sealed class AttackAbilityUpgrade : IMessage<AttackAbilityUpgrade>, IMessage, IEquatable<AttackAbilityUpgrade>, IDeepCloneable<AttackAbilityUpgrade>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AttackAbilityUpgrade <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AttackAbilityUpgrade> _parser; //Field offset: 0x0
	public const int PrerequisiteFieldNumber = 1; //Field offset: 0x0
	public const int AttackModifierKeyFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Prerequisite prerequisite_; //Field offset: 0x18
	private uint attackModifierKey_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public uint AttackModifierKey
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
	public static MessageParser<AttackAbilityUpgrade> Parser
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

	private static AttackAbilityUpgrade() { }

	[DebuggerNonUserCode]
	public AttackAbilityUpgrade() { }

	[DebuggerNonUserCode]
	public AttackAbilityUpgrade(AttackAbilityUpgrade other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AttackAbilityUpgrade Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AttackAbilityUpgrade other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_AttackModifierKey() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AttackAbilityUpgrade> get_Parser() { }

	public Prerequisite get_Prerequisite() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AttackAbilityUpgrade other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AttackModifierKey(uint value) { }

	public void set_Prerequisite(Prerequisite value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

