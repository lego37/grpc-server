namespace CommonPb;

public sealed class ProfileData : IMessage<ProfileData>, IMessage, IEquatable<ProfileData>, IDeepCloneable<ProfileData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProfileData <.cctor>b__102_0() { }

	}

	private static readonly MessageParser<ProfileData> _parser; //Field offset: 0x0
	public const int LastGameInfoFieldNumber = 17; //Field offset: 0x0
	public const int AccountDataFieldNumber = 16; //Field offset: 0x0
	public const int SessionEndFieldNumber = 15; //Field offset: 0x0
	public const int SessionStartFieldNumber = 14; //Field offset: 0x0
	public const int MigrationVersionFieldNumber = 13; //Field offset: 0x0
	public const int ProgressionFieldNumber = 12; //Field offset: 0x0
	public const int IsDeveloperFieldNumber = 11; //Field offset: 0x0
	public const int CosmeticLoadoutFieldNumber = 18; //Field offset: 0x0
	public const int LastSessionFieldNumber = 8; //Field offset: 0x0
	public const int SelectedDeckFieldNumber = 7; //Field offset: 0x0
	public const int ProfileLocksFieldNumber = 9; //Field offset: 0x0
	public const int DecksFieldNumber = 5; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int IsAliasFieldNumber = 4; //Field offset: 0x0
	public const int NameFieldNumber = 2; //Field offset: 0x0
	public const int SteamIdFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<Deck> _repeated_decks_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProfileId id_; //Field offset: 0x18
	private string name_; //Field offset: 0x20
	private ulong steamId_; //Field offset: 0x28
	private bool isAlias_; //Field offset: 0x30
	private readonly RepeatedField<Deck> decks_; //Field offset: 0x38
	private Deck selectedDeck_; //Field offset: 0x40
	private ServiceHandle lastSession_; //Field offset: 0x48
	private ProfileLocks profileLocks_; //Field offset: 0x50
	private bool isDeveloper_; //Field offset: 0x58
	private PlayerProgression progression_; //Field offset: 0x60
	private uint migrationVersion_; //Field offset: 0x68
	private SessionTime sessionStart_; //Field offset: 0x70
	private SessionTime sessionEnd_; //Field offset: 0x78
	private AccountData accountData_; //Field offset: 0x80
	private GameConnectionInfo lastGameInfo_; //Field offset: 0x88
	private CosmeticLoadout cosmeticLoadout_; //Field offset: 0x90

	[DebuggerNonUserCode]
	public AccountData AccountData
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public CosmeticLoadout CosmeticLoadout
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<Deck> Decks
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ProfileId Id
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool IsAlias
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool IsDeveloper
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameConnectionInfo LastGameInfo
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ServiceHandle LastSession
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint MigrationVersion
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProfileData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProfileLocks ProfileLocks
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerProgression Progression
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Deck SelectedDeck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SessionTime SessionEnd
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SessionTime SessionStart
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ulong SteamId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static ProfileData() { }

	[DebuggerNonUserCode]
	public ProfileData() { }

	[DebuggerNonUserCode]
	public ProfileData(ProfileData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProfileData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ProfileData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AccountData get_AccountData() { }

	public CosmeticLoadout get_CosmeticLoadout() { }

	public RepeatedField<Deck> get_Decks() { }

	public static MessageDescriptor get_Descriptor() { }

	public ProfileId get_Id() { }

	public bool get_IsAlias() { }

	public bool get_IsDeveloper() { }

	public GameConnectionInfo get_LastGameInfo() { }

	public ServiceHandle get_LastSession() { }

	public uint get_MigrationVersion() { }

	public string get_Name() { }

	public static MessageParser<ProfileData> get_Parser() { }

	public ProfileLocks get_ProfileLocks() { }

	public PlayerProgression get_Progression() { }

	public Deck get_SelectedDeck() { }

	public SessionTime get_SessionEnd() { }

	public SessionTime get_SessionStart() { }

	public ulong get_SteamId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProfileData other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AccountData(AccountData value) { }

	public void set_CosmeticLoadout(CosmeticLoadout value) { }

	public void set_Id(ProfileId value) { }

	public void set_IsAlias(bool value) { }

	public void set_IsDeveloper(bool value) { }

	public void set_LastGameInfo(GameConnectionInfo value) { }

	public void set_LastSession(ServiceHandle value) { }

	public void set_MigrationVersion(uint value) { }

	public void set_Name(string value) { }

	public void set_ProfileLocks(ProfileLocks value) { }

	public void set_Progression(PlayerProgression value) { }

	public void set_SelectedDeck(Deck value) { }

	public void set_SessionEnd(SessionTime value) { }

	public void set_SessionStart(SessionTime value) { }

	public void set_SteamId(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

