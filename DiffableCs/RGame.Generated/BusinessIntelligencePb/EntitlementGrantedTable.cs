namespace BusinessIntelligencePb;

public sealed class EntitlementGrantedTable : IMessage<EntitlementGrantedTable>, IMessage, IEquatable<EntitlementGrantedTable>, IDeepCloneable<EntitlementGrantedTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EntitlementGrantedTable <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<EntitlementGrantedTable> _parser; //Field offset: 0x0
	public const int NFeatureFlagsFieldNumber = 1; //Field offset: 0x0
	public const int NTransactionIdFieldNumber = 2; //Field offset: 0x0
	public const int AEntitlementsFieldNumber = 3; //Field offset: 0x0
	public const int ISourceFieldNumber = 4; //Field offset: 0x0
	public const int ITrackIdFieldNumber = 5; //Field offset: 0x0
	public const int ITrackIndexFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_aEntitlements_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong nFeatureFlags_; //Field offset: 0x18
	private ulong nTransactionId_; //Field offset: 0x20
	private readonly RepeatedField<UInt32> aEntitlements_; //Field offset: 0x28
	private RewardSourceType iSource_; //Field offset: 0x30
	private uint iTrackId_; //Field offset: 0x34
	private uint iTrackIndex_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> AEntitlements
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public RewardSourceType ISource
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ITrackId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ITrackIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ulong NFeatureFlags
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong NTransactionId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<EntitlementGrantedTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	private static EntitlementGrantedTable() { }

	[DebuggerNonUserCode]
	public EntitlementGrantedTable() { }

	[DebuggerNonUserCode]
	public EntitlementGrantedTable(EntitlementGrantedTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EntitlementGrantedTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EntitlementGrantedTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_AEntitlements() { }

	public static MessageDescriptor get_Descriptor() { }

	public RewardSourceType get_ISource() { }

	public uint get_ITrackId() { }

	public uint get_ITrackIndex() { }

	public ulong get_NFeatureFlags() { }

	public ulong get_NTransactionId() { }

	public static MessageParser<EntitlementGrantedTable> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EntitlementGrantedTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ISource(RewardSourceType value) { }

	public void set_ITrackId(uint value) { }

	public void set_ITrackIndex(uint value) { }

	public void set_NFeatureFlags(ulong value) { }

	public void set_NTransactionId(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

