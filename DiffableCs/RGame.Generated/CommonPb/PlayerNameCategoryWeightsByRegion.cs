namespace CommonPb;

public sealed class PlayerNameCategoryWeightsByRegion : IMessage<PlayerNameCategoryWeightsByRegion>, IMessage, IEquatable<PlayerNameCategoryWeightsByRegion>, IDeepCloneable<PlayerNameCategoryWeightsByRegion>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerNameCategoryWeightsByRegion <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PlayerNameCategoryWeightsByRegion> _parser; //Field offset: 0x0
	public const int RegionFieldNumber = 1; //Field offset: 0x0
	public const int WeightsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<PlayerNameCategoryWeight> _repeated_weights_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Region region_; //Field offset: 0x18
	private readonly RepeatedField<PlayerNameCategoryWeight> weights_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerNameCategoryWeightsByRegion> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayerNameCategoryWeight> Weights
	{
		 get { } //Length: 5
	}

	private static PlayerNameCategoryWeightsByRegion() { }

	[DebuggerNonUserCode]
	public PlayerNameCategoryWeightsByRegion() { }

	[DebuggerNonUserCode]
	public PlayerNameCategoryWeightsByRegion(PlayerNameCategoryWeightsByRegion other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerNameCategoryWeightsByRegion Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerNameCategoryWeightsByRegion other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerNameCategoryWeightsByRegion> get_Parser() { }

	public Region get_Region() { }

	public RepeatedField<PlayerNameCategoryWeight> get_Weights() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerNameCategoryWeightsByRegion other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Region(Region value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

