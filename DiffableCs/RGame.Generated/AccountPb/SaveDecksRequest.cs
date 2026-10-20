namespace AccountPb;

public sealed class SaveDecksRequest : IMessage<SaveDecksRequest>, IMessage, IEquatable<SaveDecksRequest>, IDeepCloneable<SaveDecksRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SaveDecksRequest <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<SaveDecksRequest> _parser; //Field offset: 0x0
	public const int SelectedDeckFieldNumber = 1; //Field offset: 0x0
	public const int DecksFieldNumber = 2; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 3; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<Deck> _repeated_decks_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Deck selectedDeck_; //Field offset: 0x18
	private readonly RepeatedField<Deck> decks_; //Field offset: 0x20
	private PlayerHandle playerHandle_; //Field offset: 0x28
	private BICommonFields biCommonFields_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public BICommonFields BiCommonFields
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<Deck> Decks
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SaveDecksRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Deck SelectedDeck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SaveDecksRequest() { }

	[DebuggerNonUserCode]
	public SaveDecksRequest() { }

	[DebuggerNonUserCode]
	public SaveDecksRequest(SaveDecksRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SaveDecksRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SaveDecksRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BICommonFields get_BiCommonFields() { }

	public RepeatedField<Deck> get_Decks() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SaveDecksRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public Deck get_SelectedDeck() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SaveDecksRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_SelectedDeck(Deck value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

