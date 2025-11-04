namespace FrontPb;

public sealed class SaveDeckRequest : IMessage<SaveDeckRequest>, IMessage, IEquatable<SaveDeckRequest>, IDeepCloneable<SaveDeckRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SaveDeckRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SaveDeckRequest> _parser; //Field offset: 0x0
	public const int DeckFieldNumber = 1; //Field offset: 0x0
	public const int DeckIndexFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Deck deck_; //Field offset: 0x18
	private uint deckIndex_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public Deck Deck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint DeckIndex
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
	public static MessageParser<SaveDeckRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static SaveDeckRequest() { }

	[DebuggerNonUserCode]
	public SaveDeckRequest() { }

	[DebuggerNonUserCode]
	public SaveDeckRequest(SaveDeckRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SaveDeckRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SaveDeckRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public Deck get_Deck() { }

	public uint get_DeckIndex() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SaveDeckRequest> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SaveDeckRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Deck(Deck value) { }

	public void set_DeckIndex(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

