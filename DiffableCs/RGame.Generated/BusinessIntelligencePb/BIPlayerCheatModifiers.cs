namespace BusinessIntelligencePb;

public sealed class BIPlayerCheatModifiers : IMessage<BIPlayerCheatModifiers>, IMessage, IEquatable<BIPlayerCheatModifiers>, IDeepCloneable<BIPlayerCheatModifiers>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BIPlayerCheatModifiers <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<BIPlayerCheatModifiers> _parser; //Field offset: 0x0
	public const int FResourceMultiplierFieldNumber = 1; //Field offset: 0x0
	public const int FHealthMultiplierFieldNumber = 2; //Field offset: 0x0
	public const int FDamageMultiplierFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private double fResourceMultiplier_; //Field offset: 0x18
	private double fHealthMultiplier_; //Field offset: 0x20
	private double fDamageMultiplier_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public double FDamageMultiplier
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double FHealthMultiplier
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double FResourceMultiplier
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public static MessageParser<BIPlayerCheatModifiers> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static BIPlayerCheatModifiers() { }

	[DebuggerNonUserCode]
	public BIPlayerCheatModifiers() { }

	[DebuggerNonUserCode]
	public BIPlayerCheatModifiers(BIPlayerCheatModifiers other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BIPlayerCheatModifiers Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BIPlayerCheatModifiers other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public double get_FDamageMultiplier() { }

	public double get_FHealthMultiplier() { }

	public double get_FResourceMultiplier() { }

	public static MessageParser<BIPlayerCheatModifiers> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BIPlayerCheatModifiers other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FDamageMultiplier(double value) { }

	public void set_FHealthMultiplier(double value) { }

	public void set_FResourceMultiplier(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

