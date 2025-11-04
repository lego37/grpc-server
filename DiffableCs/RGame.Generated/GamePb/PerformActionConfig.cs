namespace GamePb;

public sealed class PerformActionConfig : IMessage<PerformActionConfig>, IMessage, IEquatable<PerformActionConfig>, IDeepCloneable<PerformActionConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PerformActionConfig <.cctor>b__40_0() { }

	}

	internal enum PerformActionOneofCase
	{
		None = 0,
		PerformSummon = 1,
		PerformTeleport = 2,
		PerformTeleportToNearest = 3,
	}

	private static readonly MessageParser<PerformActionConfig> _parser; //Field offset: 0x0
	public const int PerformSummonFieldNumber = 1; //Field offset: 0x0
	public const int PerformTeleportFieldNumber = 2; //Field offset: 0x0
	public const int PerformTeleportToNearestFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object performAction_; //Field offset: 0x18
	private PerformActionOneofCase performActionCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<PerformActionConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PerformActionOneofCase PerformActionCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PerformSummon PerformSummon
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public PerformTeleport PerformTeleport
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public PerformTeleportToNearest PerformTeleportToNearest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static PerformActionConfig() { }

	[DebuggerNonUserCode]
	public PerformActionConfig() { }

	[DebuggerNonUserCode]
	public PerformActionConfig(PerformActionConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearPerformAction() { }

	[DebuggerNonUserCode]
	public override PerformActionConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PerformActionConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PerformActionConfig> get_Parser() { }

	public PerformActionOneofCase get_PerformActionCase() { }

	public PerformSummon get_PerformSummon() { }

	public PerformTeleport get_PerformTeleport() { }

	public PerformTeleportToNearest get_PerformTeleportToNearest() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PerformActionConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PerformSummon(PerformSummon value) { }

	public void set_PerformTeleport(PerformTeleport value) { }

	public void set_PerformTeleportToNearest(PerformTeleportToNearest value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

