namespace CommonPb;

public sealed class BattlePassConfig : IMessage<BattlePassConfig>, IMessage, IEquatable<BattlePassConfig>, IDeepCloneable<BattlePassConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BattlePassConfig <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<BattlePassConfig> _parser; //Field offset: 0x0
	public const int BattlePassFreeProgressionIdFieldNumber = 1; //Field offset: 0x0
	public const int BattlePassPaidProgressionIdFieldNumber = 2; //Field offset: 0x0
	public const int BattlePassEntitlementIdFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint battlePassFreeProgressionId_; //Field offset: 0x18
	private uint battlePassPaidProgressionId_; //Field offset: 0x1C
	private uint battlePassEntitlementId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public uint BattlePassEntitlementId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint BattlePassFreeProgressionId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint BattlePassPaidProgressionId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<BattlePassConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static BattlePassConfig() { }

	[DebuggerNonUserCode]
	public BattlePassConfig() { }

	[DebuggerNonUserCode]
	public BattlePassConfig(BattlePassConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BattlePassConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BattlePassConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_BattlePassEntitlementId() { }

	public uint get_BattlePassFreeProgressionId() { }

	public uint get_BattlePassPaidProgressionId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<BattlePassConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BattlePassConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BattlePassEntitlementId(uint value) { }

	public void set_BattlePassFreeProgressionId(uint value) { }

	public void set_BattlePassPaidProgressionId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

