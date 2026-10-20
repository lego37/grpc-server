namespace CommonPb;

public sealed class PlayerNameCategoryWeight : IMessage<PlayerNameCategoryWeight>, IMessage, IEquatable<PlayerNameCategoryWeight>, IDeepCloneable<PlayerNameCategoryWeight>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerNameCategoryWeight <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PlayerNameCategoryWeight> _parser; //Field offset: 0x0
	public const int CategoryFieldNumber = 1; //Field offset: 0x0
	public const int WeightFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerNameCategory category_; //Field offset: 0x18
	private uint weight_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public PlayerNameCategory Category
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
	public static MessageParser<PlayerNameCategoryWeight> Parser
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

	private static PlayerNameCategoryWeight() { }

	[DebuggerNonUserCode]
	public PlayerNameCategoryWeight() { }

	[DebuggerNonUserCode]
	public PlayerNameCategoryWeight(PlayerNameCategoryWeight other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerNameCategoryWeight Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerNameCategoryWeight other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public PlayerNameCategory get_Category() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerNameCategoryWeight> get_Parser() { }

	public uint get_Weight() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerNameCategoryWeight other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Category(PlayerNameCategory value) { }

	public void set_Weight(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

