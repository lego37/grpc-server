namespace CommonPb;

public sealed class AIDeck : IMessage<AIDeck>, IMessage, IEquatable<AIDeck>, IDeepCloneable<AIDeck>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIDeck <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AIDeck> _parser; //Field offset: 0x0
	public const int DeckFieldNumber = 1; //Field offset: 0x0
	public const int CharacterPresetIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Deck deck_; //Field offset: 0x18
	private uint characterPresetId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public uint CharacterPresetId
	{
		 get { } //Length: 4
		 set { } //Length: 4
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
	public static MessageParser<AIDeck> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AIDeck() { }

	[DebuggerNonUserCode]
	public AIDeck() { }

	[DebuggerNonUserCode]
	public AIDeck(AIDeck other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIDeck Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIDeck other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_CharacterPresetId() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AIDeck> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIDeck other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CharacterPresetId(uint value) { }

	public void set_Deck(Deck value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

