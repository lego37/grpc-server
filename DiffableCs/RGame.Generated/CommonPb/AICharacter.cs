namespace CommonPb;

public sealed class AICharacter : IMessage<AICharacter>, IMessage, IEquatable<AICharacter>, IDeepCloneable<AICharacter>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AICharacter <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AICharacter> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int CharacterDefFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint id_; //Field offset: 0x18
	private AICharacterDefinition characterDef_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public AICharacterDefinition CharacterDef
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
	public uint Id
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<AICharacter> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AICharacter() { }

	[DebuggerNonUserCode]
	public AICharacter() { }

	[DebuggerNonUserCode]
	public AICharacter(AICharacter other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AICharacter Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AICharacter other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AICharacterDefinition get_CharacterDef() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Id() { }

	public static MessageParser<AICharacter> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AICharacter other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CharacterDef(AICharacterDefinition value) { }

	public void set_Id(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

