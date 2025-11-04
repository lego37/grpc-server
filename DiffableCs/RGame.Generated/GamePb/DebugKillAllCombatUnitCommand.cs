namespace GamePb;

public sealed class DebugKillAllCombatUnitCommand : IMessage<DebugKillAllCombatUnitCommand>, IMessage, IEquatable<DebugKillAllCombatUnitCommand>, IDeepCloneable<DebugKillAllCombatUnitCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugKillAllCombatUnitCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugKillAllCombatUnitCommand> _parser; //Field offset: 0x0
	public const int ArmyIdFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint armyId_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public uint ArmyId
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
	public static MessageParser<DebugKillAllCombatUnitCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugKillAllCombatUnitCommand() { }

	[DebuggerNonUserCode]
	public DebugKillAllCombatUnitCommand() { }

	[DebuggerNonUserCode]
	public DebugKillAllCombatUnitCommand(DebugKillAllCombatUnitCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugKillAllCombatUnitCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugKillAllCombatUnitCommand other) { }

	public uint get_ArmyId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugKillAllCombatUnitCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugKillAllCombatUnitCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ArmyId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

