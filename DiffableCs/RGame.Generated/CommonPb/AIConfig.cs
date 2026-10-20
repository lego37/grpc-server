namespace CommonPb;

public sealed class AIConfig : IMessage<AIConfig>, IMessage, IEquatable<AIConfig>, IDeepCloneable<AIConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIConfig <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<AIConfig> _parser; //Field offset: 0x0
	public const int CheatModifiersByDifficultyLevelFieldNumber = 6; //Field offset: 0x0
	public const int CheatModifiersByRatingFieldNumber = 5; //Field offset: 0x0
	public const int AiProfileRatingFieldNumber = 3; //Field offset: 0x0
	public const int DecksFieldNumber = 4; //Field offset: 0x0
	public const int LosingAiFieldNumber = 1; //Field offset: 0x0
	public const int AiProfileIdFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<AIDeck> _repeated_decks_codec; //Field offset: 0x8
	private static readonly FieldCodec<AICheatModifierByRating> _repeated_cheatModifiersByRating_codec; //Field offset: 0x10
	private static readonly Codec<Int32, AICheatModifier> _map_cheatModifiersByDifficultyLevel_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool losingAi_; //Field offset: 0x18
	private uint aiProfileId_; //Field offset: 0x1C
	private AIRating aiProfileRating_; //Field offset: 0x20
	private readonly RepeatedField<AIDeck> decks_; //Field offset: 0x28
	private readonly RepeatedField<AICheatModifierByRating> cheatModifiersByRating_; //Field offset: 0x30
	private readonly MapField<Int32, AICheatModifier> cheatModifiersByDifficultyLevel_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public uint AiProfileId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public AIRating AiProfileRating
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public MapField<Int32, AICheatModifier> CheatModifiersByDifficultyLevel
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AICheatModifierByRating> CheatModifiersByRating
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AIDeck> Decks
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool LosingAi
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AIConfig() { }

	[DebuggerNonUserCode]
	public AIConfig() { }

	[DebuggerNonUserCode]
	public AIConfig(AIConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_AiProfileId() { }

	public AIRating get_AiProfileRating() { }

	public MapField<Int32, AICheatModifier> get_CheatModifiersByDifficultyLevel() { }

	public RepeatedField<AICheatModifierByRating> get_CheatModifiersByRating() { }

	public RepeatedField<AIDeck> get_Decks() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_LosingAi() { }

	public static MessageParser<AIConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiProfileId(uint value) { }

	public void set_AiProfileRating(AIRating value) { }

	public void set_LosingAi(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

