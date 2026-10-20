namespace CommonPb;

public sealed class AICheatModifier : IMessage<AICheatModifier>, IMessage, IEquatable<AICheatModifier>, IDeepCloneable<AICheatModifier>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AICheatModifier <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<AICheatModifier> _parser; //Field offset: 0x0
	public const int ResourceMultiplierFieldNumber = 1; //Field offset: 0x0
	public const int ArmyDamageMultiplierFieldNumber = 2; //Field offset: 0x0
	public const int ArmyHealthMultiplierFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long resourceMultiplier_; //Field offset: 0x18
	private long armyDamageMultiplier_; //Field offset: 0x20
	private long armyHealthMultiplier_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public long ArmyDamageMultiplier
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long ArmyHealthMultiplier
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<AICheatModifier> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long ResourceMultiplier
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static AICheatModifier() { }

	[DebuggerNonUserCode]
	public AICheatModifier() { }

	[DebuggerNonUserCode]
	public AICheatModifier(AICheatModifier other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AICheatModifier Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AICheatModifier other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public long get_ArmyDamageMultiplier() { }

	public long get_ArmyHealthMultiplier() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AICheatModifier> get_Parser() { }

	public long get_ResourceMultiplier() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AICheatModifier other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ArmyDamageMultiplier(long value) { }

	public void set_ArmyHealthMultiplier(long value) { }

	public void set_ResourceMultiplier(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

