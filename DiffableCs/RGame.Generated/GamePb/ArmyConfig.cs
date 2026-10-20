namespace GamePb;

public sealed class ArmyConfig : IMessage<ArmyConfig>, IMessage, IEquatable<ArmyConfig>, IDeepCloneable<ArmyConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ArmyConfig <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<ArmyConfig> _parser; //Field offset: 0x0
	public const int ArmyIdFieldNumber = 1; //Field offset: 0x0
	public const int PlayersFieldNumber = 2; //Field offset: 0x0
	public const int DeckFieldNumber = 3; //Field offset: 0x0
	public const int ModifiersFieldNumber = 7; //Field offset: 0x0
	public const int AllianceIdFieldNumber = 4; //Field offset: 0x0
	public const int PortraitIdFieldNumber = 6; //Field offset: 0x0
	public const int BannerIdFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<PlayerGameHandle> _repeated_players_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint armyId_; //Field offset: 0x18
	private readonly RepeatedField<PlayerGameHandle> players_; //Field offset: 0x20
	private Deck deck_; //Field offset: 0x28
	private uint allianceId_; //Field offset: 0x30
	private uint bannerId_; //Field offset: 0x34
	private uint portraitId_; //Field offset: 0x38
	private ArmyModifiers modifiers_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public uint AllianceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ArmyId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint BannerId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public Deck Deck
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
	public ArmyModifiers Modifiers
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ArmyConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayerGameHandle> Players
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public uint PortraitId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static ArmyConfig() { }

	[DebuggerNonUserCode]
	public ArmyConfig() { }

	[DebuggerNonUserCode]
	public ArmyConfig(ArmyConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ArmyConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ArmyConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_AllianceId() { }

	public uint get_ArmyId() { }

	public uint get_BannerId() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public ArmyModifiers get_Modifiers() { }

	public static MessageParser<ArmyConfig> get_Parser() { }

	public RepeatedField<PlayerGameHandle> get_Players() { }

	public uint get_PortraitId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ArmyConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AllianceId(uint value) { }

	public void set_ArmyId(uint value) { }

	public void set_BannerId(uint value) { }

	public void set_Deck(Deck value) { }

	public void set_Modifiers(ArmyModifiers value) { }

	public void set_PortraitId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

