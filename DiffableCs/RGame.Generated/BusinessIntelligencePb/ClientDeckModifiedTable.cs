namespace BusinessIntelligencePb;

public sealed class ClientDeckModifiedTable : IMessage<ClientDeckModifiedTable>, IMessage, IEquatable<ClientDeckModifiedTable>, IDeepCloneable<ClientDeckModifiedTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientDeckModifiedTable <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<ClientDeckModifiedTable> _parser; //Field offset: 0x0
	public const int IUnitIdFieldNumber = 12; //Field offset: 0x0
	public const int SDeckIdFieldNumber = 13; //Field offset: 0x0
	public const int IActionFieldNumber = 14; //Field offset: 0x0
	public const int ADeckUnitsFieldNumber = 15; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_aDeckUnits_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint iUnitId_; //Field offset: 0x18
	private string sDeckId_; //Field offset: 0x20
	private BIClientDeckModifiedActionType iAction_; //Field offset: 0x28
	private readonly RepeatedField<UInt32> aDeckUnits_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ADeckUnits
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public BIClientDeckModifiedActionType IAction
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IUnitId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientDeckModifiedTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SDeckId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static ClientDeckModifiedTable() { }

	[DebuggerNonUserCode]
	public ClientDeckModifiedTable() { }

	[DebuggerNonUserCode]
	public ClientDeckModifiedTable(ClientDeckModifiedTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientDeckModifiedTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientDeckModifiedTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_ADeckUnits() { }

	public static MessageDescriptor get_Descriptor() { }

	public BIClientDeckModifiedActionType get_IAction() { }

	public uint get_IUnitId() { }

	public static MessageParser<ClientDeckModifiedTable> get_Parser() { }

	public string get_SDeckId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientDeckModifiedTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IAction(BIClientDeckModifiedActionType value) { }

	public void set_IUnitId(uint value) { }

	public void set_SDeckId(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

