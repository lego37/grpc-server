namespace CommonPb;

public sealed class AIPlayerNameConfig : IMessage<AIPlayerNameConfig>, IMessage, IEquatable<AIPlayerNameConfig>, IDeepCloneable<AIPlayerNameConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIPlayerNameConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AIPlayerNameConfig> _parser; //Field offset: 0x0
	public const int AiNamesFieldNumber = 1; //Field offset: 0x0
	public const int CategoryWeightsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<PlayerName> _repeated_aiNames_codec; //Field offset: 0x8
	private static readonly FieldCodec<PlayerNameCategoryWeightsByRegion> _repeated_categoryWeights_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<PlayerName> aiNames_; //Field offset: 0x18
	private readonly RepeatedField<PlayerNameCategoryWeightsByRegion> categoryWeights_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<PlayerName> AiNames
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayerNameCategoryWeightsByRegion> CategoryWeights
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIPlayerNameConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AIPlayerNameConfig() { }

	[DebuggerNonUserCode]
	public AIPlayerNameConfig() { }

	[DebuggerNonUserCode]
	public AIPlayerNameConfig(AIPlayerNameConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIPlayerNameConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(AIPlayerNameConfig other) { }

	public RepeatedField<PlayerName> get_AiNames() { }

	public RepeatedField<PlayerNameCategoryWeightsByRegion> get_CategoryWeights() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AIPlayerNameConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIPlayerNameConfig other) { }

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

