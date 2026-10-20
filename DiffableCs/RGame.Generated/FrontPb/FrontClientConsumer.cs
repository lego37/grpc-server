namespace FrontPb;

public sealed class FrontClientConsumer : IMessage<FrontClientConsumer>, IMessage, IEquatable<FrontClientConsumer>, IDeepCloneable<FrontClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FrontClientConsumer <.cctor>b__166_0() { }

	}

	internal enum FrontClientMessagesOneofCase
	{
		None = 0,
		VersionResponse = 10,
		FilteredEnvironmentsResponse = 11,
		LoginResponse = 12,
		DebugInfoUpdate = 13,
		MatchmakingQueueUpdate = 14,
		CreateGameResponse = 15,
		MatchmakingGameFoundNotification = 16,
		ProfileResponse = 17,
		SaveDecksResponse = 18,
		GetGameVersionsResponse = 19,
		SaveProfileNotification = 20,
		InvitePlayerToPartyResponse = 21,
		CancelInviteToPartyResponse = 22,
		PartyInviteUpdateNotification = 23,
		PartyInviteRequestNotification = 24,
		PartyInviteReplyResponse = 25,
		PartyDisbandedNotification = 26,
		SaveDeckResponse = 27,
		CustomGameCreatedNotification = 28,
		CreateLobbyResponse = 29,
		UpdateLobbyStateResponse = 30,
		LobbyStateNotification = 31,
		LobbyClosedNotification = 32,
		ServiceEventNotification = 33,
		ReconcileProgressionResponse = 34,
		FreeUnitRotationChangedNotification = 35,
		SaveCosmeticLoadoutRequest = 36,
		ClearLastGameConnInfoResponse = 37,
		ValidateJudgeLoginResponse = 38,
		JudgePayResponse = 39,
		JudgeTimingNotification = 40,
		DisconnectNotification = 41,
	}

	private static readonly MessageParser<FrontClientConsumer> _parser; //Field offset: 0x0
	public const int PartyDisbandedNotificationFieldNumber = 26; //Field offset: 0x0
	public const int SaveDeckResponseFieldNumber = 27; //Field offset: 0x0
	public const int CustomGameCreatedNotificationFieldNumber = 28; //Field offset: 0x0
	public const int CreateLobbyResponseFieldNumber = 29; //Field offset: 0x0
	public const int UpdateLobbyStateResponseFieldNumber = 30; //Field offset: 0x0
	public const int LobbyStateNotificationFieldNumber = 31; //Field offset: 0x0
	public const int LobbyClosedNotificationFieldNumber = 32; //Field offset: 0x0
	public const int PartyInviteReplyResponseFieldNumber = 25; //Field offset: 0x0
	public const int ServiceEventNotificationFieldNumber = 33; //Field offset: 0x0
	public const int FreeUnitRotationChangedNotificationFieldNumber = 35; //Field offset: 0x0
	public const int SaveCosmeticLoadoutRequestFieldNumber = 36; //Field offset: 0x0
	public const int ClearLastGameConnInfoResponseFieldNumber = 37; //Field offset: 0x0
	public const int ValidateJudgeLoginResponseFieldNumber = 38; //Field offset: 0x0
	public const int JudgePayResponseFieldNumber = 39; //Field offset: 0x0
	public const int JudgeTimingNotificationFieldNumber = 40; //Field offset: 0x0
	public const int DisconnectNotificationFieldNumber = 41; //Field offset: 0x0
	public const int ReconcileProgressionResponseFieldNumber = 34; //Field offset: 0x0
	public const int PartyInviteRequestNotificationFieldNumber = 24; //Field offset: 0x0
	public const int PartyInviteUpdateNotificationFieldNumber = 23; //Field offset: 0x0
	public const int CancelInviteToPartyResponseFieldNumber = 22; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int VersionResponseFieldNumber = 10; //Field offset: 0x0
	public const int FilteredEnvironmentsResponseFieldNumber = 11; //Field offset: 0x0
	public const int LoginResponseFieldNumber = 12; //Field offset: 0x0
	public const int MatchmakingQueueUpdateFieldNumber = 14; //Field offset: 0x0
	public const int DebugInfoUpdateFieldNumber = 13; //Field offset: 0x0
	public const int MatchmakingGameFoundNotificationFieldNumber = 16; //Field offset: 0x0
	public const int ProfileResponseFieldNumber = 17; //Field offset: 0x0
	public const int SaveDecksResponseFieldNumber = 18; //Field offset: 0x0
	public const int GetGameVersionsResponseFieldNumber = 19; //Field offset: 0x0
	public const int SaveProfileNotificationFieldNumber = 20; //Field offset: 0x0
	public const int InvitePlayerToPartyResponseFieldNumber = 21; //Field offset: 0x0
	public const int CreateGameResponseFieldNumber = 15; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object frontClientMessages_; //Field offset: 0x28
	private FrontClientMessagesOneofCase frontClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public CancelInviteToPartyResponse CancelInviteToPartyResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClearLastGameConnectionInfoResponse ClearLastGameConnInfoResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CreateGameResponse CreateGameResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CreateLobbyResponse CreateLobbyResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CustomGameCreatedNotification CustomGameCreatedNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugInfoUpdateNotification DebugInfoUpdate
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
	public DisconnectNotification DisconnectNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public Error Error
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetFilteredEnvironmentsResponse FilteredEnvironmentsResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public FreeUnitRotationChangedNotification FreeUnitRotationChangedNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public FrontClientMessagesOneofCase FrontClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetGameVersionsResponse GetGameVersionsResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public InvitePlayerToPartyResponse InvitePlayerToPartyResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public JudgePayResponse JudgePayResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public JudgeTimingNotification JudgeTimingNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LobbyClosedNotification LobbyClosedNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LobbyStateNotification LobbyStateNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LoginResponse LoginResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MatchmakingGameFoundNotification MatchmakingGameFoundNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MatchmakingQueueUpdate MatchmakingQueueUpdate
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MessageContext MessageContext
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<FrontClientConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PartyDisbandedNotification PartyDisbandedNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public PartyInviteReplyResponse PartyInviteReplyResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public PartyInviteRequestNotification PartyInviteRequestNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public PartyInviteUpdateNotification PartyInviteUpdateNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProfileResponse ProfileResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ReconcileProgressionResponse ReconcileProgressionResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveCosmeticLoadoutResponse SaveCosmeticLoadoutRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveDeckResponse SaveDeckResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveDecksResponse SaveDecksResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveProfileNotification SaveProfileNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ServiceEventNotification ServiceEventNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateLobbyStateResponse UpdateLobbyStateResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ValidateJudgeLoginResponse ValidateJudgeLoginResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientCheckVersionResponse VersionResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static FrontClientConsumer() { }

	[DebuggerNonUserCode]
	public FrontClientConsumer(FrontClientConsumer other) { }

	[DebuggerNonUserCode]
	public FrontClientConsumer() { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearFrontClientMessages() { }

	[DebuggerNonUserCode]
	public override FrontClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(FrontClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CancelInviteToPartyResponse get_CancelInviteToPartyResponse() { }

	public ClearLastGameConnectionInfoResponse get_ClearLastGameConnInfoResponse() { }

	public CreateGameResponse get_CreateGameResponse() { }

	public CreateLobbyResponse get_CreateLobbyResponse() { }

	public CustomGameCreatedNotification get_CustomGameCreatedNotification() { }

	public DebugInfoUpdateNotification get_DebugInfoUpdate() { }

	public static MessageDescriptor get_Descriptor() { }

	public DisconnectNotification get_DisconnectNotification() { }

	public Error get_Error() { }

	public GetFilteredEnvironmentsResponse get_FilteredEnvironmentsResponse() { }

	public FreeUnitRotationChangedNotification get_FreeUnitRotationChangedNotification() { }

	public FrontClientMessagesOneofCase get_FrontClientMessagesCase() { }

	public GetGameVersionsResponse get_GetGameVersionsResponse() { }

	public InvitePlayerToPartyResponse get_InvitePlayerToPartyResponse() { }

	public JudgePayResponse get_JudgePayResponse() { }

	public JudgeTimingNotification get_JudgeTimingNotification() { }

	public LobbyClosedNotification get_LobbyClosedNotification() { }

	public LobbyStateNotification get_LobbyStateNotification() { }

	public LoginResponse get_LoginResponse() { }

	public MatchmakingGameFoundNotification get_MatchmakingGameFoundNotification() { }

	public MatchmakingQueueUpdate get_MatchmakingQueueUpdate() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<FrontClientConsumer> get_Parser() { }

	public PartyDisbandedNotification get_PartyDisbandedNotification() { }

	public PartyInviteReplyResponse get_PartyInviteReplyResponse() { }

	public PartyInviteRequestNotification get_PartyInviteRequestNotification() { }

	public PartyInviteUpdateNotification get_PartyInviteUpdateNotification() { }

	public ProfileResponse get_ProfileResponse() { }

	public ReconcileProgressionResponse get_ReconcileProgressionResponse() { }

	public SaveCosmeticLoadoutResponse get_SaveCosmeticLoadoutRequest() { }

	public SaveDeckResponse get_SaveDeckResponse() { }

	public SaveDecksResponse get_SaveDecksResponse() { }

	public SaveProfileNotification get_SaveProfileNotification() { }

	public ServiceEventNotification get_ServiceEventNotification() { }

	public UpdateLobbyStateResponse get_UpdateLobbyStateResponse() { }

	public ValidateJudgeLoginResponse get_ValidateJudgeLoginResponse() { }

	public ClientCheckVersionResponse get_VersionResponse() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(FrontClientConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CancelInviteToPartyResponse(CancelInviteToPartyResponse value) { }

	public void set_ClearLastGameConnInfoResponse(ClearLastGameConnectionInfoResponse value) { }

	public void set_CreateGameResponse(CreateGameResponse value) { }

	public void set_CreateLobbyResponse(CreateLobbyResponse value) { }

	public void set_CustomGameCreatedNotification(CustomGameCreatedNotification value) { }

	public void set_DebugInfoUpdate(DebugInfoUpdateNotification value) { }

	public void set_DisconnectNotification(DisconnectNotification value) { }

	public void set_Error(Error value) { }

	public void set_FilteredEnvironmentsResponse(GetFilteredEnvironmentsResponse value) { }

	public void set_FreeUnitRotationChangedNotification(FreeUnitRotationChangedNotification value) { }

	public void set_GetGameVersionsResponse(GetGameVersionsResponse value) { }

	public void set_InvitePlayerToPartyResponse(InvitePlayerToPartyResponse value) { }

	public void set_JudgePayResponse(JudgePayResponse value) { }

	public void set_JudgeTimingNotification(JudgeTimingNotification value) { }

	public void set_LobbyClosedNotification(LobbyClosedNotification value) { }

	public void set_LobbyStateNotification(LobbyStateNotification value) { }

	public void set_LoginResponse(LoginResponse value) { }

	public void set_MatchmakingGameFoundNotification(MatchmakingGameFoundNotification value) { }

	public void set_MatchmakingQueueUpdate(MatchmakingQueueUpdate value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_PartyDisbandedNotification(PartyDisbandedNotification value) { }

	public void set_PartyInviteReplyResponse(PartyInviteReplyResponse value) { }

	public void set_PartyInviteRequestNotification(PartyInviteRequestNotification value) { }

	public void set_PartyInviteUpdateNotification(PartyInviteUpdateNotification value) { }

	public void set_ProfileResponse(ProfileResponse value) { }

	public void set_ReconcileProgressionResponse(ReconcileProgressionResponse value) { }

	public void set_SaveCosmeticLoadoutRequest(SaveCosmeticLoadoutResponse value) { }

	public void set_SaveDeckResponse(SaveDeckResponse value) { }

	public void set_SaveDecksResponse(SaveDecksResponse value) { }

	public void set_SaveProfileNotification(SaveProfileNotification value) { }

	public void set_ServiceEventNotification(ServiceEventNotification value) { }

	public void set_UpdateLobbyStateResponse(UpdateLobbyStateResponse value) { }

	public void set_ValidateJudgeLoginResponse(ValidateJudgeLoginResponse value) { }

	public void set_VersionResponse(ClientCheckVersionResponse value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

