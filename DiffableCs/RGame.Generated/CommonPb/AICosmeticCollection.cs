namespace CommonPb;

public sealed class AICosmeticCollection : IMessage<AICosmeticCollection>, IMessage, IEquatable<AICosmeticCollection>, IDeepCloneable<AICosmeticCollection>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AICosmeticCollection <.cctor>b__82_0() { }

	}

	private static readonly MessageParser<AICosmeticCollection> _parser; //Field offset: 0x0
	public const int ExpansionSkinIdsFieldNumber = 5; //Field offset: 0x0
	public const int SprayIdsFieldNumber = 8; //Field offset: 0x0
	public const int ArmyColorIdsFieldNumber = 4; //Field offset: 0x0
	public const int EmoteIntroIdsFieldNumber = 9; //Field offset: 0x0
	public const int FatalitySkinIdsFieldNumber = 7; //Field offset: 0x0
	public const int EmoteLoseIdsFieldNumber = 10; //Field offset: 0x0
	public const int CoreSkinIdsFieldNumber = 3; //Field offset: 0x0
	public const int PortraitIdsFieldNumber = 2; //Field offset: 0x0
	public const int EmoteWinIdsFieldNumber = 11; //Field offset: 0x0
	public const int BannerIdsFieldNumber = 1; //Field offset: 0x0
	public const int EmoteWellPlayedIdsFieldNumber = 12; //Field offset: 0x0
	public const int WorkerSkinIdsFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_bannerIds_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt32> _repeated_portraitIds_codec; //Field offset: 0x10
	private static readonly FieldCodec<UInt32> _repeated_coreSkinIds_codec; //Field offset: 0x18
	private static readonly FieldCodec<UInt32> _repeated_armyColorIds_codec; //Field offset: 0x20
	private static readonly FieldCodec<UInt32> _repeated_expansionSkinIds_codec; //Field offset: 0x28
	private static readonly FieldCodec<UInt32> _repeated_workerSkinIds_codec; //Field offset: 0x30
	private static readonly FieldCodec<UInt32> _repeated_fatalitySkinIds_codec; //Field offset: 0x38
	private static readonly FieldCodec<UInt32> _repeated_sprayIds_codec; //Field offset: 0x40
	private static readonly FieldCodec<UInt32> _repeated_emoteIntroIds_codec; //Field offset: 0x48
	private static readonly FieldCodec<UInt32> _repeated_emoteLoseIds_codec; //Field offset: 0x50
	private static readonly FieldCodec<UInt32> _repeated_emoteWinIds_codec; //Field offset: 0x58
	private static readonly FieldCodec<UInt32> _repeated_emoteWellPlayedIds_codec; //Field offset: 0x60
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UInt32> bannerIds_; //Field offset: 0x18
	private readonly RepeatedField<UInt32> portraitIds_; //Field offset: 0x20
	private readonly RepeatedField<UInt32> coreSkinIds_; //Field offset: 0x28
	private readonly RepeatedField<UInt32> armyColorIds_; //Field offset: 0x30
	private readonly RepeatedField<UInt32> expansionSkinIds_; //Field offset: 0x38
	private readonly RepeatedField<UInt32> workerSkinIds_; //Field offset: 0x40
	private readonly RepeatedField<UInt32> fatalitySkinIds_; //Field offset: 0x48
	private readonly RepeatedField<UInt32> sprayIds_; //Field offset: 0x50
	private readonly RepeatedField<UInt32> emoteIntroIds_; //Field offset: 0x58
	private readonly RepeatedField<UInt32> emoteLoseIds_; //Field offset: 0x60
	private readonly RepeatedField<UInt32> emoteWinIds_; //Field offset: 0x68
	private readonly RepeatedField<UInt32> emoteWellPlayedIds_; //Field offset: 0x70

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ArmyColorIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> BannerIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> CoreSkinIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> EmoteIntroIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> EmoteLoseIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> EmoteWellPlayedIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> EmoteWinIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ExpansionSkinIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> FatalitySkinIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<AICosmeticCollection> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> PortraitIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> SprayIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> WorkerSkinIds
	{
		 get { } //Length: 5
	}

	private static AICosmeticCollection() { }

	[DebuggerNonUserCode]
	public AICosmeticCollection() { }

	[DebuggerNonUserCode]
	public AICosmeticCollection(AICosmeticCollection other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AICosmeticCollection Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AICosmeticCollection other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_ArmyColorIds() { }

	public RepeatedField<UInt32> get_BannerIds() { }

	public RepeatedField<UInt32> get_CoreSkinIds() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<UInt32> get_EmoteIntroIds() { }

	public RepeatedField<UInt32> get_EmoteLoseIds() { }

	public RepeatedField<UInt32> get_EmoteWellPlayedIds() { }

	public RepeatedField<UInt32> get_EmoteWinIds() { }

	public RepeatedField<UInt32> get_ExpansionSkinIds() { }

	public RepeatedField<UInt32> get_FatalitySkinIds() { }

	public static MessageParser<AICosmeticCollection> get_Parser() { }

	public RepeatedField<UInt32> get_PortraitIds() { }

	public RepeatedField<UInt32> get_SprayIds() { }

	public RepeatedField<UInt32> get_WorkerSkinIds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AICosmeticCollection other) { }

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

