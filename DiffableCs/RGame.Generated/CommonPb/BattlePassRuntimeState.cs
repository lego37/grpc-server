namespace CommonPb;

public sealed class BattlePassRuntimeState : IMessage<BattlePassRuntimeState>, IMessage, IEquatable<BattlePassRuntimeState>, IDeepCloneable<BattlePassRuntimeState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BattlePassRuntimeState <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<BattlePassRuntimeState> _parser; //Field offset: 0x0
	public const int BattlePassFreeFieldNumber = 1; //Field offset: 0x0
	public const int BattlePassPaidFieldNumber = 2; //Field offset: 0x0
	public const int BattlePassEntitlementIdFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionRuntimeState battlePassFree_; //Field offset: 0x18
	private ProgressionRuntimeState battlePassPaid_; //Field offset: 0x20
	private uint battlePassEntitlementId_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public uint BattlePassEntitlementId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ProgressionRuntimeState BattlePassFree
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ProgressionRuntimeState BattlePassPaid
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
	public static MessageParser<BattlePassRuntimeState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static BattlePassRuntimeState() { }

	[DebuggerNonUserCode]
	public BattlePassRuntimeState() { }

	[DebuggerNonUserCode]
	public BattlePassRuntimeState(BattlePassRuntimeState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BattlePassRuntimeState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BattlePassRuntimeState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_BattlePassEntitlementId() { }

	public ProgressionRuntimeState get_BattlePassFree() { }

	public ProgressionRuntimeState get_BattlePassPaid() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<BattlePassRuntimeState> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BattlePassRuntimeState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BattlePassEntitlementId(uint value) { }

	public void set_BattlePassFree(ProgressionRuntimeState value) { }

	public void set_BattlePassPaid(ProgressionRuntimeState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

