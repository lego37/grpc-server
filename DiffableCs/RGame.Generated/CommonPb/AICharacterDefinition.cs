namespace CommonPb;

public sealed class AICharacterDefinition : IMessage<AICharacterDefinition>, IMessage, IEquatable<AICharacterDefinition>, IDeepCloneable<AICharacterDefinition>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AICharacterDefinition <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<AICharacterDefinition> _parser; //Field offset: 0x0
	public const int NameLocKeyIdFieldNumber = 1; //Field offset: 0x0
	public const int DeckFieldNumber = 2; //Field offset: 0x0
	public const int CosmeticFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long nameLocKeyId_; //Field offset: 0x18
	private Deck deck_; //Field offset: 0x20
	private AICosmetic cosmetic_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public AICosmetic Cosmetic
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Deck Deck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long NameLocKeyId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<AICharacterDefinition> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AICharacterDefinition() { }

	[DebuggerNonUserCode]
	public AICharacterDefinition() { }

	[DebuggerNonUserCode]
	public AICharacterDefinition(AICharacterDefinition other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AICharacterDefinition Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AICharacterDefinition other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AICosmetic get_Cosmetic() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_NameLocKeyId() { }

	public static MessageParser<AICharacterDefinition> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AICharacterDefinition other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Cosmetic(AICosmetic value) { }

	public void set_Deck(Deck value) { }

	public void set_NameLocKeyId(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

