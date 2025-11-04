namespace BusinessIntelligencePb;

public sealed class BIClientTelemetryNotification : IMessage<BIClientTelemetryNotification>, IMessage, IEquatable<BIClientTelemetryNotification>, IDeepCloneable<BIClientTelemetryNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BIClientTelemetryNotification <.cctor>b__64_0() { }

	}

	internal enum BiClientMessagesOneofCase
	{
		None = 0,
		SampleClientTelemetry = 1,
		ClientWalletTelemetry = 2,
		ClientFtueTelemetry = 3,
		ClientWalletBalanceTelemetry = 4,
		ClientErrorEventTelemetry = 5,
		ClientShopErrorTelemetry = 6,
		ClientOptionTelemetry = 7,
		ClientDeckModifiedTelemetry = 9,
		ClientCosmeticsModifiedTelemetry = 10,
	}

	private static readonly MessageParser<BIClientTelemetryNotification> _parser; //Field offset: 0x0
	public const int SampleClientTelemetryFieldNumber = 1; //Field offset: 0x0
	public const int ClientWalletTelemetryFieldNumber = 2; //Field offset: 0x0
	public const int ClientFtueTelemetryFieldNumber = 3; //Field offset: 0x0
	public const int ClientWalletBalanceTelemetryFieldNumber = 4; //Field offset: 0x0
	public const int ClientErrorEventTelemetryFieldNumber = 5; //Field offset: 0x0
	public const int ClientShopErrorTelemetryFieldNumber = 6; //Field offset: 0x0
	public const int ClientOptionTelemetryFieldNumber = 7; //Field offset: 0x0
	public const int ClientDeckModifiedTelemetryFieldNumber = 9; //Field offset: 0x0
	public const int ClientCosmeticsModifiedTelemetryFieldNumber = 10; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object biClientMessages_; //Field offset: 0x18
	private BiClientMessagesOneofCase biClientMessagesCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public BiClientMessagesOneofCase BiClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ClientCosmeticsModifiedTable ClientCosmeticsModifiedTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientDeckModifiedTable ClientDeckModifiedTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientErrorEventTable ClientErrorEventTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientFTUEEventTable ClientFtueTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientOptionModifiedEventTable ClientOptionTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientShopErrorEventTable ClientShopErrorTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientWalletBalanceTable ClientWalletBalanceTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientWalletEventTable ClientWalletTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<BIClientTelemetryNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SampleClientTelemetryEventTable SampleClientTelemetry
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static BIClientTelemetryNotification() { }

	[DebuggerNonUserCode]
	public BIClientTelemetryNotification() { }

	[DebuggerNonUserCode]
	public BIClientTelemetryNotification(BIClientTelemetryNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearBiClientMessages() { }

	[DebuggerNonUserCode]
	public override BIClientTelemetryNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BIClientTelemetryNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BiClientMessagesOneofCase get_BiClientMessagesCase() { }

	public ClientCosmeticsModifiedTable get_ClientCosmeticsModifiedTelemetry() { }

	public ClientDeckModifiedTable get_ClientDeckModifiedTelemetry() { }

	public ClientErrorEventTable get_ClientErrorEventTelemetry() { }

	public ClientFTUEEventTable get_ClientFtueTelemetry() { }

	public ClientOptionModifiedEventTable get_ClientOptionTelemetry() { }

	public ClientShopErrorEventTable get_ClientShopErrorTelemetry() { }

	public ClientWalletBalanceTable get_ClientWalletBalanceTelemetry() { }

	public ClientWalletEventTable get_ClientWalletTelemetry() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<BIClientTelemetryNotification> get_Parser() { }

	public SampleClientTelemetryEventTable get_SampleClientTelemetry() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BIClientTelemetryNotification other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ClientCosmeticsModifiedTelemetry(ClientCosmeticsModifiedTable value) { }

	public void set_ClientDeckModifiedTelemetry(ClientDeckModifiedTable value) { }

	public void set_ClientErrorEventTelemetry(ClientErrorEventTable value) { }

	public void set_ClientFtueTelemetry(ClientFTUEEventTable value) { }

	public void set_ClientOptionTelemetry(ClientOptionModifiedEventTable value) { }

	public void set_ClientShopErrorTelemetry(ClientShopErrorEventTable value) { }

	public void set_ClientWalletBalanceTelemetry(ClientWalletBalanceTable value) { }

	public void set_ClientWalletTelemetry(ClientWalletEventTable value) { }

	public void set_SampleClientTelemetry(SampleClientTelemetryEventTable value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

