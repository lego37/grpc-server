namespace CommonPb;

public sealed class SoftCurrencyGrantBundleSize : IMessage<SoftCurrencyGrantBundleSize>, IMessage, IEquatable<SoftCurrencyGrantBundleSize>, IDeepCloneable<SoftCurrencyGrantBundleSize>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SoftCurrencyGrantBundleSize <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SoftCurrencyGrantBundleSize> _parser; //Field offset: 0x0
	public const int EntitlementIdFieldNumber = 1; //Field offset: 0x0
	public const int BundledAmountFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint entitlementId_; //Field offset: 0x18
	private uint bundledAmount_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public uint BundledAmount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public uint EntitlementId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<SoftCurrencyGrantBundleSize> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	private static SoftCurrencyGrantBundleSize() { }

	[DebuggerNonUserCode]
	public SoftCurrencyGrantBundleSize() { }

	[DebuggerNonUserCode]
	public SoftCurrencyGrantBundleSize(SoftCurrencyGrantBundleSize other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SoftCurrencyGrantBundleSize Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SoftCurrencyGrantBundleSize other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_BundledAmount() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_EntitlementId() { }

	public static MessageParser<SoftCurrencyGrantBundleSize> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SoftCurrencyGrantBundleSize other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BundledAmount(uint value) { }

	public void set_EntitlementId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

