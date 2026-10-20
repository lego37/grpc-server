namespace CommonPb;

public sealed class RestrictedPlayerNameConfig : IMessage<RestrictedPlayerNameConfig>, IMessage, IEquatable<RestrictedPlayerNameConfig>, IDeepCloneable<RestrictedPlayerNameConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RestrictedPlayerNameConfig <.cctor>b__47_0() { }

		internal int <.cctor>b__47_1(Region x) { }

		internal Region <.cctor>b__47_2(int x) { }

	}

	private static readonly MessageParser<RestrictedPlayerNameConfig> _parser; //Field offset: 0x0
	public const int DefaultWeightsFieldNumber = 5; //Field offset: 0x0
	public const int RestrictedCountryCodesFieldNumber = 4; //Field offset: 0x0
	public const int CategoryWeightsFieldNumber = 2; //Field offset: 0x0
	public const int RestrictedRegionsFieldNumber = 3; //Field offset: 0x0
	public const int NamesFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<PlayerName> _repeated_names_codec; //Field offset: 0x8
	private static readonly FieldCodec<PlayerNameCategoryWeightsByCountryCode> _repeated_categoryWeights_codec; //Field offset: 0x10
	private static readonly FieldCodec<Region> _repeated_restrictedRegions_codec; //Field offset: 0x18
	private static readonly FieldCodec<Country> _repeated_restrictedCountryCodes_codec; //Field offset: 0x20
	private static readonly FieldCodec<PlayerNameCategoryWeight> _repeated_defaultWeights_codec; //Field offset: 0x28
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<PlayerName> names_; //Field offset: 0x18
	private readonly RepeatedField<PlayerNameCategoryWeightsByCountryCode> categoryWeights_; //Field offset: 0x20
	private readonly RepeatedField<Region> restrictedRegions_; //Field offset: 0x28
	private readonly RepeatedField<Country> restrictedCountryCodes_; //Field offset: 0x30
	private readonly RepeatedField<PlayerNameCategoryWeight> defaultWeights_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public RepeatedField<PlayerNameCategoryWeightsByCountryCode> CategoryWeights
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayerNameCategoryWeight> DefaultWeights
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayerName> Names
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<RestrictedPlayerNameConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<Country> RestrictedCountryCodes
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<Region> RestrictedRegions
	{
		 get { } //Length: 5
	}

	private static RestrictedPlayerNameConfig() { }

	[DebuggerNonUserCode]
	public RestrictedPlayerNameConfig() { }

	[DebuggerNonUserCode]
	public RestrictedPlayerNameConfig(RestrictedPlayerNameConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override RestrictedPlayerNameConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(RestrictedPlayerNameConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<PlayerNameCategoryWeightsByCountryCode> get_CategoryWeights() { }

	public RepeatedField<PlayerNameCategoryWeight> get_DefaultWeights() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<PlayerName> get_Names() { }

	public static MessageParser<RestrictedPlayerNameConfig> get_Parser() { }

	public RepeatedField<Country> get_RestrictedCountryCodes() { }

	public RepeatedField<Region> get_RestrictedRegions() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RestrictedPlayerNameConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

