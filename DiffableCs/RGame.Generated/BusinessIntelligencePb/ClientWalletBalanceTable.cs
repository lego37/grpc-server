namespace BusinessIntelligencePb;

public sealed class ClientWalletBalanceTable : IMessage<ClientWalletBalanceTable>, IMessage, IEquatable<ClientWalletBalanceTable>, IDeepCloneable<ClientWalletBalanceTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientWalletBalanceTable <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ClientWalletBalanceTable> _parser; //Field offset: 0x0
	public const int ISoftCurrencyBalanceFieldNumber = 12; //Field offset: 0x0
	public const int IHardCurrencyBalanceFieldNumber = 13; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int iSoftCurrencyBalance_; //Field offset: 0x18
	private int iHardCurrencyBalance_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int IHardCurrencyBalance
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int ISoftCurrencyBalance
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientWalletBalanceTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ClientWalletBalanceTable() { }

	[DebuggerNonUserCode]
	public ClientWalletBalanceTable() { }

	[DebuggerNonUserCode]
	public ClientWalletBalanceTable(ClientWalletBalanceTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientWalletBalanceTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientWalletBalanceTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_IHardCurrencyBalance() { }

	public int get_ISoftCurrencyBalance() { }

	public static MessageParser<ClientWalletBalanceTable> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientWalletBalanceTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IHardCurrencyBalance(int value) { }

	public void set_ISoftCurrencyBalance(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

