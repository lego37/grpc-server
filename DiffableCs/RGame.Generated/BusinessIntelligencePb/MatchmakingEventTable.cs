namespace BusinessIntelligencePb;

public sealed class MatchmakingEventTable : IMessage<MatchmakingEventTable>, IMessage, IEquatable<MatchmakingEventTable>, IDeepCloneable<MatchmakingEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingEventTable <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<MatchmakingEventTable> _parser; //Field offset: 0x0
	public const int BIsCancelledFieldNumber = 7; //Field offset: 0x0
	public const int FUtilityScoreFieldNumber = 6; //Field offset: 0x0
	public const int SGameIdFieldNumber = 5; //Field offset: 0x0
	public const int JPlayersFieldNumber = 8; //Field offset: 0x0
	public const int IEventDayFieldNumber = 3; //Field offset: 0x0
	public const int IGameModeFieldNumber = 4; //Field offset: 0x0
	public const int SServerBuildIdFieldNumber = 2; //Field offset: 0x0
	public const int IRegionFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Region iRegion_; //Field offset: 0x18
	private string sServerBuildId_; //Field offset: 0x20
	private int iEventDay_; //Field offset: 0x28
	private GameMode iGameMode_; //Field offset: 0x2C
	private string sGameId_; //Field offset: 0x30
	private double fUtilityScore_; //Field offset: 0x38
	private bool bIsCancelled_; //Field offset: 0x40
	private string jPlayers_; //Field offset: 0x48

	[DebuggerNonUserCode]
	public bool BIsCancelled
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
	public double FUtilityScore
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public int IEventDay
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
	public static MessageParser<MatchmakingEventTable> Parser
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

	private static MatchmakingEventTable() { }

	[DebuggerNonUserCode]
	public MatchmakingEventTable() { }

	[DebuggerNonUserCode]
	public MatchmakingEventTable(MatchmakingEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_BIsCancelled() { }

	public static MessageDescriptor get_Descriptor() { }

	public double get_FUtilityScore() { }

	public int get_IEventDay() { }

	public GameMode get_IGameMode() { }

	public Region get_IRegion() { }

	public string get_JPlayers() { }

	public static MessageParser<MatchmakingEventTable> get_Parser() { }

	public string get_SGameId() { }

	public string get_SServerBuildId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingEventTable other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BIsCancelled(bool value) { }

	public void set_FUtilityScore(double value) { }

	public void set_IEventDay(int value) { }

	public void set_IGameMode(GameMode value) { }

	public void set_IRegion(Region value) { }

	public void set_JPlayers(string value) { }

	public void set_SGameId(string value) { }

	public void set_SServerBuildId(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

