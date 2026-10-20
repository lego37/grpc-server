namespace AccountPb;

public sealed class SaveSelectedDeckRequest : IMessage<SaveSelectedDeckRequest>, IMessage, IEquatable<SaveSelectedDeckRequest>, IDeepCloneable<SaveSelectedDeckRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SaveSelectedDeckRequest <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<SaveSelectedDeckRequest> _parser; //Field offset: 0x0
	public const int DeckFieldNumber = 1; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 2; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Deck deck_; //Field offset: 0x18
	private PlayerHandle playerHandle_; //Field offset: 0x20
	private BICommonFields biCommonFields_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public BICommonFields BiCommonFields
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
	public static MessageParser<SaveSelectedDeckRequest> Parser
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

	private static SaveSelectedDeckRequest() { }

	[DebuggerNonUserCode]
	public SaveSelectedDeckRequest() { }

	[DebuggerNonUserCode]
	public SaveSelectedDeckRequest(SaveSelectedDeckRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SaveSelectedDeckRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SaveSelectedDeckRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BICommonFields get_BiCommonFields() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SaveSelectedDeckRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SaveSelectedDeckRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_Deck(Deck value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

