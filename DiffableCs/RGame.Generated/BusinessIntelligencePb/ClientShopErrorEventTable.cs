namespace BusinessIntelligencePb;

public sealed class ClientShopErrorEventTable : IMessage<ClientShopErrorEventTable>, IMessage, IEquatable<ClientShopErrorEventTable>, IDeepCloneable<ClientShopErrorEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientShopErrorEventTable <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<ClientShopErrorEventTable> _parser; //Field offset: 0x0
	public const int IEntitlementIdFieldNumber = 12; //Field offset: 0x0
	public const int ICurrencyTypeFieldNumber = 13; //Field offset: 0x0
	public const int ICurrencyBalanceFieldNumber = 14; //Field offset: 0x0
	public const int IErrorTypeFieldNumber = 15; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint iEntitlementId_; //Field offset: 0x18
	private SteamDigitalCurrencyType iCurrencyType_; //Field offset: 0x1C
	private int iCurrencyBalance_; //Field offset: 0x20
	private BIClientShopErrorType iErrorType_; //Field offset: 0x24

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ICurrencyBalance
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
	public uint IEntitlementId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public BIClientShopErrorType IErrorType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientShopErrorEventTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ClientShopErrorEventTable() { }

	[DebuggerNonUserCode]
	public ClientShopErrorEventTable() { }

	[DebuggerNonUserCode]
	public ClientShopErrorEventTable(ClientShopErrorEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientShopErrorEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientShopErrorEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ICurrencyBalance() { }

	public SteamDigitalCurrencyType get_ICurrencyType() { }

	public uint get_IEntitlementId() { }

	public BIClientShopErrorType get_IErrorType() { }

	public static MessageParser<ClientShopErrorEventTable> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientShopErrorEventTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ICurrencyBalance(int value) { }

	public void set_ICurrencyType(SteamDigitalCurrencyType value) { }

	public void set_IEntitlementId(uint value) { }

	public void set_IErrorType(BIClientShopErrorType value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

