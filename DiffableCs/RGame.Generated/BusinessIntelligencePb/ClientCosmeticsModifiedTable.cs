namespace BusinessIntelligencePb;

public sealed class ClientCosmeticsModifiedTable : IMessage<ClientCosmeticsModifiedTable>, IMessage, IEquatable<ClientCosmeticsModifiedTable>, IDeepCloneable<ClientCosmeticsModifiedTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientCosmeticsModifiedTable <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ClientCosmeticsModifiedTable> _parser; //Field offset: 0x0
	public const int INewCosmeticIdFieldNumber = 1; //Field offset: 0x0
	public const int IOldCosmeticIdFieldNumber = 2; //Field offset: 0x0
	public const int ACosmeticsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_aCosmetics_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint iNewCosmeticId_; //Field offset: 0x18
	private uint iOldCosmeticId_; //Field offset: 0x1C
	private readonly RepeatedField<UInt32> aCosmetics_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ACosmetics
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint INewCosmeticId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IOldCosmeticId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientCosmeticsModifiedTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ClientCosmeticsModifiedTable() { }

	[DebuggerNonUserCode]
	public ClientCosmeticsModifiedTable() { }

	[DebuggerNonUserCode]
	public ClientCosmeticsModifiedTable(ClientCosmeticsModifiedTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientCosmeticsModifiedTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientCosmeticsModifiedTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_ACosmetics() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_INewCosmeticId() { }

	public uint get_IOldCosmeticId() { }

	public static MessageParser<ClientCosmeticsModifiedTable> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientCosmeticsModifiedTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_INewCosmeticId(uint value) { }

	public void set_IOldCosmeticId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

