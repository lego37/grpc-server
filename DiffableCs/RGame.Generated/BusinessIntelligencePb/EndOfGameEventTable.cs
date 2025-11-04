namespace BusinessIntelligencePb;

public sealed class EndOfGameEventTable : IMessage<EndOfGameEventTable>, IMessage, IEquatable<EndOfGameEventTable>, IDeepCloneable<EndOfGameEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EndOfGameEventTable <.cctor>b__82_0() { }

	}

	private static readonly MessageParser<EndOfGameEventTable> _parser; //Field offset: 0x0
	public const int BIsSuddenDeathFieldNumber = 11; //Field offset: 0x0
	public const int JPlayersFieldNumber = 10; //Field offset: 0x0
	public const int IEventDayFieldNumber = 9; //Field offset: 0x0
	public const int IGameDurationSecondsFieldNumber = 8; //Field offset: 0x0
	public const int TsGameEndFieldNumber = 7; //Field offset: 0x0
	public const int BWasZombieGameFieldNumber = 12; //Field offset: 0x0
	public const int BIsAiFilledFieldNumber = 5; //Field offset: 0x0
	public const int TsGameStartFieldNumber = 6; //Field offset: 0x0
	public const int IGameModeFieldNumber = 3; //Field offset: 0x0
	public const int SServerBuildIdFieldNumber = 2; //Field offset: 0x0
	public const int SGameIdFieldNumber = 4; //Field offset: 0x0
	public const int IRegionFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Region iRegion_; //Field offset: 0x18
	private string sServerBuildId_; //Field offset: 0x20
	private GameMode iGameMode_; //Field offset: 0x28
	private string sGameId_; //Field offset: 0x30
	private bool bIsAiFilled_; //Field offset: 0x38
	private long tsGameStart_; //Field offset: 0x40
	private long tsGameEnd_; //Field offset: 0x48
	private uint iGameDurationSeconds_; //Field offset: 0x50
	private int iEventDay_; //Field offset: 0x54
	private string jPlayers_; //Field offset: 0x58
	private bool bIsSuddenDeath_; //Field offset: 0x60
	private bool bWasZombieGame_; //Field offset: 0x61

	[DebuggerNonUserCode]
	public bool BIsAiFilled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BIsSuddenDeath
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BWasZombieGame
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int IEventDay
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IGameDurationSeconds
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameMode IGameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public Region IRegion
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public string JPlayers
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<EndOfGameEventTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SGameId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SServerBuildId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public long TsGameEnd
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long TsGameStart
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static EndOfGameEventTable() { }

	[DebuggerNonUserCode]
	public EndOfGameEventTable() { }

	[DebuggerNonUserCode]
	public EndOfGameEventTable(EndOfGameEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EndOfGameEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EndOfGameEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_BIsAiFilled() { }

	public bool get_BIsSuddenDeath() { }

	public bool get_BWasZombieGame() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_IEventDay() { }

	public uint get_IGameDurationSeconds() { }

	public GameMode get_IGameMode() { }

	public Region get_IRegion() { }

	public string get_JPlayers() { }

	public static MessageParser<EndOfGameEventTable> get_Parser() { }

	public string get_SGameId() { }

	public string get_SServerBuildId() { }

	public long get_TsGameEnd() { }

	public long get_TsGameStart() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EndOfGameEventTable other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BIsAiFilled(bool value) { }

	public void set_BIsSuddenDeath(bool value) { }

	public void set_BWasZombieGame(bool value) { }

	public void set_IEventDay(int value) { }

	public void set_IGameDurationSeconds(uint value) { }

	public void set_IGameMode(GameMode value) { }

	public void set_IRegion(Region value) { }

	public void set_JPlayers(string value) { }

	public void set_SGameId(string value) { }

	public void set_SServerBuildId(string value) { }

	public void set_TsGameEnd(long value) { }

	public void set_TsGameStart(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

