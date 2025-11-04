namespace CommonPb;

public sealed class Entitlement : IMessage<Entitlement>, IMessage, IEquatable<Entitlement>, IDeepCloneable<Entitlement>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Entitlement <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<Entitlement> _parser; //Field offset: 0x0
	public const int InventoryServiceIdFieldNumber = 1; //Field offset: 0x0
	public const int CosmeticAssetKeysFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_cosmeticAssetKeys_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint inventoryServiceId_; //Field offset: 0x18
	private readonly RepeatedField<UInt32> cosmeticAssetKeys_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> CosmeticAssetKeys
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint InventoryServiceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<Entitlement> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static Entitlement() { }

	[DebuggerNonUserCode]
	public Entitlement() { }

	[DebuggerNonUserCode]
	public Entitlement(Entitlement other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override Entitlement Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(Entitlement other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_CosmeticAssetKeys() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_InventoryServiceId() { }

	public static MessageParser<Entitlement> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Entitlement other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_InventoryServiceId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

