namespace CommonPb;

public sealed class SurveyCriteria : IMessage<SurveyCriteria>, IMessage, IEquatable<SurveyCriteria>, IDeepCloneable<SurveyCriteria>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SurveyCriteria <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<SurveyCriteria> _parser; //Field offset: 0x0
	public const int ProvingGroundsGamesWonFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong provingGroundsGamesWon_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SurveyCriteria> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ulong ProvingGroundsGamesWon
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static SurveyCriteria() { }

	[DebuggerNonUserCode]
	public SurveyCriteria() { }

	[DebuggerNonUserCode]
	public SurveyCriteria(SurveyCriteria other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SurveyCriteria Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(SurveyCriteria other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SurveyCriteria> get_Parser() { }

	public ulong get_ProvingGroundsGamesWon() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SurveyCriteria other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ProvingGroundsGamesWon(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

