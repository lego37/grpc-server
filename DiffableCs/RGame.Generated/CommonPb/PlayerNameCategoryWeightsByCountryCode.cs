namespace CommonPb;

public sealed class PlayerNameCategoryWeightsByCountryCode : IMessage<PlayerNameCategoryWeightsByCountryCode>, IMessage, IEquatable<PlayerNameCategoryWeightsByCountryCode>, IDeepCloneable<PlayerNameCategoryWeightsByCountryCode>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerNameCategoryWeightsByCountryCode <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PlayerNameCategoryWeightsByCountryCode> _parser; //Field offset: 0x0
	public const int CountryFieldNumber = 1; //Field offset: 0x0
	public const int WeightsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<PlayerNameCategoryWeight> _repeated_weights_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Country country_; //Field offset: 0x18
	private readonly RepeatedField<PlayerNameCategoryWeight> weights_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public Country Country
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
	public static MessageParser<PlayerNameCategoryWeightsByCountryCode> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayerNameCategoryWeight> Weights
	{
		 get { } //Length: 5
	}

	private static PlayerNameCategoryWeightsByCountryCode() { }

	[DebuggerNonUserCode]
	public PlayerNameCategoryWeightsByCountryCode() { }

	[DebuggerNonUserCode]
	public PlayerNameCategoryWeightsByCountryCode(PlayerNameCategoryWeightsByCountryCode other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerNameCategoryWeightsByCountryCode Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerNameCategoryWeightsByCountryCode other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public Country get_Country() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerNameCategoryWeightsByCountryCode> get_Parser() { }

	public RepeatedField<PlayerNameCategoryWeight> get_Weights() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerNameCategoryWeightsByCountryCode other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Country(Country value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

