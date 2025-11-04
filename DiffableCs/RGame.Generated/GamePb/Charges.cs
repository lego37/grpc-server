namespace GamePb;

public sealed class Charges : IMessage<Charges>, IMessage, IEquatable<Charges>, IDeepCloneable<Charges>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Charges <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<Charges> _parser; //Field offset: 0x0
	public const int MaxAmountFieldNumber = 1; //Field offset: 0x0
	public const int StartCountFieldNumber = 2; //Field offset: 0x0
	public const int CooldownFieldNumber = 3; //Field offset: 0x0
	public const int LifetimeMaxRechargesFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long maxAmount_; //Field offset: 0x18
	private long startCount_; //Field offset: 0x20
	private long cooldown_; //Field offset: 0x28
	private long lifetimeMaxRecharges_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public long Cooldown
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long LifetimeMaxRecharges
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long MaxAmount
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<Charges> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long StartCount
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static Charges() { }

	[DebuggerNonUserCode]
	public Charges() { }

	[DebuggerNonUserCode]
	public Charges(Charges other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override Charges Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(Charges other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public long get_Cooldown() { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_LifetimeMaxRecharges() { }

	public long get_MaxAmount() { }

	public static MessageParser<Charges> get_Parser() { }

	public long get_StartCount() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Charges other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Cooldown(long value) { }

	public void set_LifetimeMaxRecharges(long value) { }

	public void set_MaxAmount(long value) { }

	public void set_StartCount(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

