namespace GamePb;

public sealed class CreateGameRequest : IMessage<CreateGameRequest>, IMessage, IEquatable<CreateGameRequest>, IDeepCloneable<CreateGameRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CreateGameRequest <.cctor>b__67_0() { }

	}

	private static readonly MessageParser<CreateGameRequest> _parser; //Field offset: 0x0
	public const int DynamicGameDataFieldNumber = 10; //Field offset: 0x0
	public const int PlayersQueuedTogetherFieldNumber = 8; //Field offset: 0x0
	public const int IsCustomGameFieldNumber = 7; //Field offset: 0x0
	public const int MatchmakingContextFieldNumber = 11; //Field offset: 0x0
	public const int GameModeFieldNumber = 5; //Field offset: 0x0
	public const int GameConfigParametersFieldNumber = 6; //Field offset: 0x0
	public const int RegionFieldNumber = 3; //Field offset: 0x0
	public const int GameDataFieldNumber = 2; //Field offset: 0x0
	public const int MatchmakingGameFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<PlayersQueuedTogether> _repeated_playersQueuedTogether_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameData gameData_; //Field offset: 0x18
	private Region region_; //Field offset: 0x20
	private bool matchmakingGame_; //Field offset: 0x24
	private GameMode gameMode_; //Field offset: 0x28
	private GameConfigParameters gameConfigParameters_; //Field offset: 0x30
	private bool isCustomGame_; //Field offset: 0x38
	private readonly RepeatedField<PlayersQueuedTogether> playersQueuedTogether_; //Field offset: 0x40
	private DynamicGameConfig dynamicGameData_; //Field offset: 0x48
	private MatchmakingContext matchmakingContext_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public DynamicGameConfig DynamicGameData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public GameConfigParameters GameConfigParameters
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public GameData GameData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool IsCustomGame
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingContext MatchmakingContext
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool MatchmakingGame
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<CreateGameRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayersQueuedTogether> PlayersQueuedTogether
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static CreateGameRequest() { }

	[DebuggerNonUserCode]
	public CreateGameRequest() { }

	[DebuggerNonUserCode]
	public CreateGameRequest(CreateGameRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CreateGameRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CreateGameRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public DynamicGameConfig get_DynamicGameData() { }

	public GameConfigParameters get_GameConfigParameters() { }

	public GameData get_GameData() { }

	public GameMode get_GameMode() { }

	public bool get_IsCustomGame() { }

	public MatchmakingContext get_MatchmakingContext() { }

	public bool get_MatchmakingGame() { }

	public static MessageParser<CreateGameRequest> get_Parser() { }

	public RepeatedField<PlayersQueuedTogether> get_PlayersQueuedTogether() { }

	public Region get_Region() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CreateGameRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DynamicGameData(DynamicGameConfig value) { }

	public void set_GameConfigParameters(GameConfigParameters value) { }

	public void set_GameData(GameData value) { }

	public void set_GameMode(GameMode value) { }

	public void set_IsCustomGame(bool value) { }

	public void set_MatchmakingContext(MatchmakingContext value) { }

	public void set_MatchmakingGame(bool value) { }

	public void set_Region(Region value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

