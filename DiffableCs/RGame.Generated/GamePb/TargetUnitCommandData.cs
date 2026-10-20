namespace GamePb;

public sealed class TargetUnitCommandData : IMessage<TargetUnitCommandData>, IMessage, IEquatable<TargetUnitCommandData>, IDeepCloneable<TargetUnitCommandData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TargetUnitCommandData <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<TargetUnitCommandData> _parser; //Field offset: 0x0
	public const int TargetEntityIdFieldNumber = 1; //Field offset: 0x0
	public const int IsFocusFireFieldNumber = 2; //Field offset: 0x0
	public const int IsStickyPriorityTargetFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint targetEntityId_; //Field offset: 0x18
	private bool isFocusFire_; //Field offset: 0x1C
	private bool isStickyPriorityTarget_; //Field offset: 0x1D

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool IsFocusFire
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool IsStickyPriorityTarget
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<TargetUnitCommandData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint TargetEntityId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static TargetUnitCommandData() { }

	[DebuggerNonUserCode]
	public TargetUnitCommandData() { }

	[DebuggerNonUserCode]
	public TargetUnitCommandData(TargetUnitCommandData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override TargetUnitCommandData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(TargetUnitCommandData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_IsFocusFire() { }

	public bool get_IsStickyPriorityTarget() { }

	public static MessageParser<TargetUnitCommandData> get_Parser() { }

	public uint get_TargetEntityId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(TargetUnitCommandData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IsFocusFire(bool value) { }

	public void set_IsStickyPriorityTarget(bool value) { }

	public void set_TargetEntityId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

