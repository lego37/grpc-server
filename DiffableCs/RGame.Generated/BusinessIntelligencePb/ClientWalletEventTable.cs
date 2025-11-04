namespace BusinessIntelligencePb;

public sealed class ClientWalletEventTable : IMessage<ClientWalletEventTable>, IMessage, IEquatable<ClientWalletEventTable>, IDeepCloneable<ClientWalletEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientWalletEventTable <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<ClientWalletEventTable> _parser; //Field offset: 0x0
	public const int ICurrencyTypeFieldNumber = 12; //Field offset: 0x0
	public const int ICurrencyDeltaFieldNumber = 13; //Field offset: 0x0
	public const int IReasonFieldNumber = 14; //Field offset: 0x0
	public const int AEntitlementsFieldNumber = 15; //Field offset: 0x0
	public const int IPreviousCurrencyBalanceFieldNumber = 16; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_aEntitlements_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SteamDigitalCurrencyType iCurrencyType_; //Field offset: 0x18
	private int iCurrencyDelta_; //Field offset: 0x1C
	private WalletEventReason iReason_; //Field offset: 0x20
	private readonly RepeatedField<UInt32> aEntitlements_; //Field offset: 0x28
	private int iPreviousCurrencyBalance_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> AEntitlements
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ICurrencyDelta
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public SteamDigitalCurrencyType ICurrencyType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IPreviousCurrencyBalance
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public WalletEventReason IReason
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientWalletEventTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ClientWalletEventTable() { }

	[DebuggerNonUserCode]
	public ClientWalletEventTable() { }

	[DebuggerNonUserCode]
	public ClientWalletEventTable(ClientWalletEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientWalletEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientWalletEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_AEntitlements() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ICurrencyDelta() { }

	public SteamDigitalCurrencyType get_ICurrencyType() { }

	public int get_IPreviousCurrencyBalance() { }

	public WalletEventReason get_IReason() { }

	public static MessageParser<ClientWalletEventTable> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientWalletEventTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ICurrencyDelta(int value) { }

	public void set_ICurrencyType(SteamDigitalCurrencyType value) { }

	public void set_IPreviousCurrencyBalance(int value) { }

	public void set_IReason(WalletEventReason value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

