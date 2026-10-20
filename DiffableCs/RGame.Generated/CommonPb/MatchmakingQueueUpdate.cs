namespace CommonPb;

public sealed class MatchmakingQueueUpdate : IMessage<MatchmakingQueueUpdate>, IMessage, IEquatable<MatchmakingQueueUpdate>, IDeepCloneable<MatchmakingQueueUpdate>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingQueueUpdate <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<MatchmakingQueueUpdate> _parser; //Field offset: 0x0
	public const int TimeEnteredQueueUnixMillisecondsFieldNumber = 9; //Field offset: 0x0
	public const int GameFoundFieldNumber = 7; //Field offset: 0x0
	public const int GameModeFieldNumber = 6; //Field offset: 0x0
	public const int RegionFieldNumber = 10; //Field offset: 0x0
	public const int RequiredVersionFieldNumber = 4; //Field offset: 0x0
	public const int RequiredDllProfileFieldNumber = 5; //Field offset: 0x0
	public const int MembersInPartyFieldNumber = 3; //Field offset: 0x0
	public const int InQueueFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<MatchmakingPartyMember> _repeated_membersInParty_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool inQueue_; //Field offset: 0x18
	private readonly RepeatedField<MatchmakingPartyMember> membersInParty_; //Field offset: 0x20
	private string requiredVersion_; //Field offset: 0x28
	private string requiredDllProfile_; //Field offset: 0x30
	private GameMode gameMode_; //Field offset: 0x38
	private bool gameFound_; //Field offset: 0x3C
	private long timeEnteredQueueUnixMilliseconds_; //Field offset: 0x40
	private Region region_; //Field offset: 0x48

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool GameFound
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool InQueue
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<MatchmakingPartyMember> MembersInParty
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingQueueUpdate> Parser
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
	public string RequiredDllProfile
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string RequiredVersion
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public long TimeEnteredQueueUnixMilliseconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static MatchmakingQueueUpdate() { }

	[DebuggerNonUserCode]
	public MatchmakingQueueUpdate() { }

	[DebuggerNonUserCode]
	public MatchmakingQueueUpdate(MatchmakingQueueUpdate other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingQueueUpdate Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingQueueUpdate other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_GameFound() { }

	public GameMode get_GameMode() { }

	public bool get_InQueue() { }

	public RepeatedField<MatchmakingPartyMember> get_MembersInParty() { }

	public static MessageParser<MatchmakingQueueUpdate> get_Parser() { }

	public Region get_Region() { }

	public string get_RequiredDllProfile() { }

	public string get_RequiredVersion() { }

	public long get_TimeEnteredQueueUnixMilliseconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingQueueUpdate other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameFound(bool value) { }

	public void set_GameMode(GameMode value) { }

	public void set_InQueue(bool value) { }

	public void set_Region(Region value) { }

	public void set_RequiredDllProfile(string value) { }

	public void set_RequiredVersion(string value) { }

	public void set_TimeEnteredQueueUnixMilliseconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

