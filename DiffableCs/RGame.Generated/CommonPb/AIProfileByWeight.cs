namespace CommonPb;

public sealed class AIProfileByWeight : IMessage<AIProfileByWeight>, IMessage, IEquatable<AIProfileByWeight>, IDeepCloneable<AIProfileByWeight>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIProfileByWeight <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AIProfileByWeight> _parser; //Field offset: 0x0
	public const int AiProfileFieldNumber = 1; //Field offset: 0x0
	public const int WeightFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AIConfig aiProfile_; //Field offset: 0x18
	private uint weight_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public AIConfig AiProfile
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
	public static MessageParser<AIProfileByWeight> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint Weight
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static AIProfileByWeight() { }

	[DebuggerNonUserCode]
	public AIProfileByWeight() { }

	[DebuggerNonUserCode]
	public AIProfileByWeight(AIProfileByWeight other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIProfileByWeight Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIProfileByWeight other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AIConfig get_AiProfile() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AIProfileByWeight> get_Parser() { }

	public uint get_Weight() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIProfileByWeight other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiProfile(AIConfig value) { }

	public void set_Weight(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

