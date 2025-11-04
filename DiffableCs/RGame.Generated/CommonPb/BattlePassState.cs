namespace CommonPb;

public sealed class BattlePassState : IMessage<BattlePassState>, IMessage, IEquatable<BattlePassState>, IDeepCloneable<BattlePassState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BattlePassState <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<BattlePassState> _parser; //Field offset: 0x0
	public const int BattlePassFreeFieldNumber = 1; //Field offset: 0x0
	public const int BattlePassPaidFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionState battlePassFree_; //Field offset: 0x18
	private ProgressionState battlePassPaid_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public ProgressionState BattlePassFree
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ProgressionState BattlePassPaid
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
	public static MessageParser<BattlePassState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static BattlePassState() { }

	[DebuggerNonUserCode]
	public BattlePassState() { }

	[DebuggerNonUserCode]
	public BattlePassState(BattlePassState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BattlePassState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BattlePassState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ProgressionState get_BattlePassFree() { }

	public ProgressionState get_BattlePassPaid() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<BattlePassState> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BattlePassState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BattlePassFree(ProgressionState value) { }

	public void set_BattlePassPaid(ProgressionState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

