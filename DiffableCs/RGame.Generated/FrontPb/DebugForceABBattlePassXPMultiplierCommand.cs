namespace FrontPb;

public sealed class DebugForceABBattlePassXPMultiplierCommand : IMessage<DebugForceABBattlePassXPMultiplierCommand>, IMessage, IEquatable<DebugForceABBattlePassXPMultiplierCommand>, IDeepCloneable<DebugForceABBattlePassXPMultiplierCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceABBattlePassXPMultiplierCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugForceABBattlePassXPMultiplierCommand> _parser; //Field offset: 0x0
	public const int MultiplierFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private double multiplier_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public double Multiplier
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceABBattlePassXPMultiplierCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugForceABBattlePassXPMultiplierCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABBattlePassXPMultiplierCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABBattlePassXPMultiplierCommand(DebugForceABBattlePassXPMultiplierCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceABBattlePassXPMultiplierCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceABBattlePassXPMultiplierCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public double get_Multiplier() { }

	public static MessageParser<DebugForceABBattlePassXPMultiplierCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceABBattlePassXPMultiplierCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Multiplier(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

