namespace FrontPb;

public sealed class LobbyStateUpdateAction : IMessage<LobbyStateUpdateAction>, IMessage, IEquatable<LobbyStateUpdateAction>, IDeepCloneable<LobbyStateUpdateAction>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LobbyStateUpdateAction <.cctor>b__60_0() { }

	}

	internal enum UpdateActionsOneofCase
	{
		None = 0,
		ChangeMode = 10,
		UpdateMember = 11,
		PromoteHost = 12,
		KickMember = 13,
		LeaveLobby = 14,
		StartGame = 15,
		ReadyToStart = 16,
		UpdateCosmetics = 17,
	}

	private static readonly MessageParser<LobbyStateUpdateAction> _parser; //Field offset: 0x0
	public const int ChangeModeFieldNumber = 10; //Field offset: 0x0
	public const int UpdateMemberFieldNumber = 11; //Field offset: 0x0
	public const int PromoteHostFieldNumber = 12; //Field offset: 0x0
	public const int KickMemberFieldNumber = 13; //Field offset: 0x0
	public const int LeaveLobbyFieldNumber = 14; //Field offset: 0x0
	public const int StartGameFieldNumber = 15; //Field offset: 0x0
	public const int ReadyToStartFieldNumber = 16; //Field offset: 0x0
	public const int UpdateCosmeticsFieldNumber = 17; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object updateActions_; //Field offset: 0x18
	private UpdateActionsOneofCase updateActionsCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public ChangeLobbyGameMode ChangeMode
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public KickLobbyMember KickMember
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LeaveLobby LeaveLobby
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<LobbyStateUpdateAction> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PromoteLobbyHost PromoteHost
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ReadyToStartLobbyGame ReadyToStart
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public TryStartLobbyGame StartGame
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateActionsOneofCase UpdateActionsCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public UpdateCosmetics UpdateCosmetics
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateLobbyMember UpdateMember
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static LobbyStateUpdateAction() { }

	[DebuggerNonUserCode]
	public LobbyStateUpdateAction() { }

	[DebuggerNonUserCode]
	public LobbyStateUpdateAction(LobbyStateUpdateAction other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearUpdateActions() { }

	[DebuggerNonUserCode]
	public override LobbyStateUpdateAction Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LobbyStateUpdateAction other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ChangeLobbyGameMode get_ChangeMode() { }

	public static MessageDescriptor get_Descriptor() { }

	public KickLobbyMember get_KickMember() { }

	public LeaveLobby get_LeaveLobby() { }

	public static MessageParser<LobbyStateUpdateAction> get_Parser() { }

	public PromoteLobbyHost get_PromoteHost() { }

	public ReadyToStartLobbyGame get_ReadyToStart() { }

	public TryStartLobbyGame get_StartGame() { }

	public UpdateActionsOneofCase get_UpdateActionsCase() { }

	public UpdateCosmetics get_UpdateCosmetics() { }

	public UpdateLobbyMember get_UpdateMember() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LobbyStateUpdateAction other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ChangeMode(ChangeLobbyGameMode value) { }

	public void set_KickMember(KickLobbyMember value) { }

	public void set_LeaveLobby(LeaveLobby value) { }

	public void set_PromoteHost(PromoteLobbyHost value) { }

	public void set_ReadyToStart(ReadyToStartLobbyGame value) { }

	public void set_StartGame(TryStartLobbyGame value) { }

	public void set_UpdateCosmetics(UpdateCosmetics value) { }

	public void set_UpdateMember(UpdateLobbyMember value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

