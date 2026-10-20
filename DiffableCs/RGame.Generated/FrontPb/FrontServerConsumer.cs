namespace FrontPb;

public sealed class FrontServerConsumer : IMessage<FrontServerConsumer>, IMessage, IEquatable<FrontServerConsumer>, IDeepCloneable<FrontServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FrontServerConsumer <.cctor>b__161_0() { }

	}

	internal enum FrontServerMessagesOneofCase
	{
		None = 0,
		CheckClientVersion = 10,
		GetFilteredEnvironments = 11,
		SteamLoginRequest = 12,
		UpdateDeck = 13,
		JoinMatchmakingQueue = 14,
		LeaveMatchmakingQueue = 15,
		CreateGameRequest = 17,
		ForceMatchmakingBatch = 18,
		UpdateInGameStatusNotification = 19,
		ProfileRequest = 20,
		SaveDecksRequest = 21,
		GetGameVersions = 22,
		InvitePlayerToPartyRequest = 23,
		CancelInviteToPartyRequest = 24,
		PartyInviteReplyRequest = 25,
		JoinMatchmakingQueueAsParty = 26,
		DisbandPartyNotification = 27,
		SaveDeckRequest = 28,
		SaveSelectedDeckRequest = 29,
		SentRichPresenceJoinRequestNotification = 30,
		BiClientTelemetryNotification = 31,
		DebugCommandNotification = 32,
		CreateLobbyRequest = 33,
		UpdateLobbyStateRequest = 34,
		TutorialPartCompleteNotification = 35,
		ReconcileProgressionRequest = 36,
		SaveCosmeticLoadoutRequest = 37,
		ClearLastGameConnInfoRequest = 38,
		ValidateJudgeLoginRequest = 39,
		JudgePayRequest = 40,
		ReportPayNotification = 41,
		Survey1CriteriaMetNotification = 42,
	}

	private static readonly MessageParser<FrontServerConsumer> _parser; //Field offset: 0x0
	public const int SaveDeckRequestFieldNumber = 28; //Field offset: 0x0
	public const int SaveSelectedDeckRequestFieldNumber = 29; //Field offset: 0x0
	public const int SentRichPresenceJoinRequestNotificationFieldNumber = 30; //Field offset: 0x0
	public const int BiClientTelemetryNotificationFieldNumber = 31; //Field offset: 0x0
	public const int DebugCommandNotificationFieldNumber = 32; //Field offset: 0x0
	public const int CreateLobbyRequestFieldNumber = 33; //Field offset: 0x0
	public const int UpdateLobbyStateRequestFieldNumber = 34; //Field offset: 0x0
	public const int TutorialPartCompleteNotificationFieldNumber = 35; //Field offset: 0x0
	public const int ReconcileProgressionRequestFieldNumber = 36; //Field offset: 0x0
	public const int SaveCosmeticLoadoutRequestFieldNumber = 37; //Field offset: 0x0
	public const int ClearLastGameConnInfoRequestFieldNumber = 38; //Field offset: 0x0
	public const int ValidateJudgeLoginRequestFieldNumber = 39; //Field offset: 0x0
	public const int JudgePayRequestFieldNumber = 40; //Field offset: 0x0
	public const int ReportPayNotificationFieldNumber = 41; //Field offset: 0x0
	public const int Survey1CriteriaMetNotificationFieldNumber = 42; //Field offset: 0x0
	public const int DisbandPartyNotificationFieldNumber = 27; //Field offset: 0x0
	public const int JoinMatchmakingQueueAsPartyFieldNumber = 26; //Field offset: 0x0
	public const int PartyInviteReplyRequestFieldNumber = 25; //Field offset: 0x0
	public const int CancelInviteToPartyRequestFieldNumber = 24; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int CheckClientVersionFieldNumber = 10; //Field offset: 0x0
	public const int GetFilteredEnvironmentsFieldNumber = 11; //Field offset: 0x0
	public const int SteamLoginRequestFieldNumber = 12; //Field offset: 0x0
	public const int UpdateDeckFieldNumber = 13; //Field offset: 0x0
	public const int LeaveMatchmakingQueueFieldNumber = 15; //Field offset: 0x0
	public const int JoinMatchmakingQueueFieldNumber = 14; //Field offset: 0x0
	public const int ForceMatchmakingBatchFieldNumber = 18; //Field offset: 0x0
	public const int UpdateInGameStatusNotificationFieldNumber = 19; //Field offset: 0x0
	public const int ProfileRequestFieldNumber = 20; //Field offset: 0x0
	public const int SaveDecksRequestFieldNumber = 21; //Field offset: 0x0
	public const int GetGameVersionsFieldNumber = 22; //Field offset: 0x0
	public const int InvitePlayerToPartyRequestFieldNumber = 23; //Field offset: 0x0
	public const int CreateGameRequestFieldNumber = 17; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private object frontServerMessages_; //Field offset: 0x20
	private FrontServerMessagesOneofCase frontServerMessagesCase_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public BIClientTelemetryNotification BiClientTelemetryNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CancelInviteToPartyRequest CancelInviteToPartyRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClientCheckVersionRequest CheckClientVersion
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ClearLastGameConnectionInfoRequest ClearLastGameConnInfoRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CreateGameRequest CreateGameRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CreateLobbyRequest CreateLobbyRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugCommandNotification DebugCommandNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public DisbandPartyNotification DisbandPartyNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ForceMatchmakingBatch ForceMatchmakingBatch
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public FrontServerMessagesOneofCase FrontServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetFilteredEnvironmentsRequest GetFilteredEnvironments
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetGameVersions GetGameVersions
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public InvitePlayerToPartyRequest InvitePlayerToPartyRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public JoinMatchmakingQueue JoinMatchmakingQueue
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public JoinMatchmakingQueueAsParty JoinMatchmakingQueueAsParty
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public JudgePayRequest JudgePayRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LeaveMatchmakingQueue LeaveMatchmakingQueue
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
	public static MessageParser<FrontServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PartyInviteReplyRequest PartyInviteReplyRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 69
	}

	[DebuggerNonUserCode]
	public ProfileRequest ProfileRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ReconcileProgressionRequest ReconcileProgressionRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ReportPayNotification ReportPayNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveCosmeticLoadoutRequest SaveCosmeticLoadoutRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveDeckRequest SaveDeckRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveDecksRequest SaveDecksRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveSelectedDeckRequest SaveSelectedDeckRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SentRichPresenceJoinRequestNotification SentRichPresenceJoinRequestNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamLoginRequest SteamLoginRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public Survey1CriteriaMetNotification Survey1CriteriaMetNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public TutorialPartCompleteNotification TutorialPartCompleteNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateDeck UpdateDeck
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateInGameStatusNotification UpdateInGameStatusNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateLobbyStateRequest UpdateLobbyStateRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ValidateJudgeLoginRequest ValidateJudgeLoginRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static FrontServerConsumer() { }

	[DebuggerNonUserCode]
	public FrontServerConsumer() { }

	[DebuggerNonUserCode]
	public FrontServerConsumer(FrontServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearFrontServerMessages() { }

	[DebuggerNonUserCode]
	public override FrontServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(FrontServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BIClientTelemetryNotification get_BiClientTelemetryNotification() { }

	public CancelInviteToPartyRequest get_CancelInviteToPartyRequest() { }

	public ClientCheckVersionRequest get_CheckClientVersion() { }

	public ClearLastGameConnectionInfoRequest get_ClearLastGameConnInfoRequest() { }

	public CreateGameRequest get_CreateGameRequest() { }

	public CreateLobbyRequest get_CreateLobbyRequest() { }

	public DebugCommandNotification get_DebugCommandNotification() { }

	public static MessageDescriptor get_Descriptor() { }

	public DisbandPartyNotification get_DisbandPartyNotification() { }

	public ForceMatchmakingBatch get_ForceMatchmakingBatch() { }

	public FrontServerMessagesOneofCase get_FrontServerMessagesCase() { }

	public GetFilteredEnvironmentsRequest get_GetFilteredEnvironments() { }

	public GetGameVersions get_GetGameVersions() { }

	public InvitePlayerToPartyRequest get_InvitePlayerToPartyRequest() { }

	public JoinMatchmakingQueue get_JoinMatchmakingQueue() { }

	public JoinMatchmakingQueueAsParty get_JoinMatchmakingQueueAsParty() { }

	public JudgePayRequest get_JudgePayRequest() { }

	public LeaveMatchmakingQueue get_LeaveMatchmakingQueue() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<FrontServerConsumer> get_Parser() { }

	public PartyInviteReplyRequest get_PartyInviteReplyRequest() { }

	public ProfileRequest get_ProfileRequest() { }

	public ReconcileProgressionRequest get_ReconcileProgressionRequest() { }

	public ReportPayNotification get_ReportPayNotification() { }

	public SaveCosmeticLoadoutRequest get_SaveCosmeticLoadoutRequest() { }

	public SaveDeckRequest get_SaveDeckRequest() { }

	public SaveDecksRequest get_SaveDecksRequest() { }

	public SaveSelectedDeckRequest get_SaveSelectedDeckRequest() { }

	public SentRichPresenceJoinRequestNotification get_SentRichPresenceJoinRequestNotification() { }

	public SteamLoginRequest get_SteamLoginRequest() { }

	public Survey1CriteriaMetNotification get_Survey1CriteriaMetNotification() { }

	public TutorialPartCompleteNotification get_TutorialPartCompleteNotification() { }

	public UpdateDeck get_UpdateDeck() { }

	public UpdateInGameStatusNotification get_UpdateInGameStatusNotification() { }

	public UpdateLobbyStateRequest get_UpdateLobbyStateRequest() { }

	public ValidateJudgeLoginRequest get_ValidateJudgeLoginRequest() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(FrontServerConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BiClientTelemetryNotification(BIClientTelemetryNotification value) { }

	public void set_CancelInviteToPartyRequest(CancelInviteToPartyRequest value) { }

	public void set_CheckClientVersion(ClientCheckVersionRequest value) { }

	public void set_ClearLastGameConnInfoRequest(ClearLastGameConnectionInfoRequest value) { }

	public void set_CreateGameRequest(CreateGameRequest value) { }

	public void set_CreateLobbyRequest(CreateLobbyRequest value) { }

	public void set_DebugCommandNotification(DebugCommandNotification value) { }

	public void set_DisbandPartyNotification(DisbandPartyNotification value) { }

	public void set_ForceMatchmakingBatch(ForceMatchmakingBatch value) { }

	public void set_GetFilteredEnvironments(GetFilteredEnvironmentsRequest value) { }

	public void set_GetGameVersions(GetGameVersions value) { }

	public void set_InvitePlayerToPartyRequest(InvitePlayerToPartyRequest value) { }

	public void set_JoinMatchmakingQueue(JoinMatchmakingQueue value) { }

	public void set_JoinMatchmakingQueueAsParty(JoinMatchmakingQueueAsParty value) { }

	public void set_JudgePayRequest(JudgePayRequest value) { }

	public void set_LeaveMatchmakingQueue(LeaveMatchmakingQueue value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_PartyInviteReplyRequest(PartyInviteReplyRequest value) { }

	public void set_ProfileRequest(ProfileRequest value) { }

	public void set_ReconcileProgressionRequest(ReconcileProgressionRequest value) { }

	public void set_ReportPayNotification(ReportPayNotification value) { }

	public void set_SaveCosmeticLoadoutRequest(SaveCosmeticLoadoutRequest value) { }

	public void set_SaveDeckRequest(SaveDeckRequest value) { }

	public void set_SaveDecksRequest(SaveDecksRequest value) { }

	public void set_SaveSelectedDeckRequest(SaveSelectedDeckRequest value) { }

	public void set_SentRichPresenceJoinRequestNotification(SentRichPresenceJoinRequestNotification value) { }

	public void set_SteamLoginRequest(SteamLoginRequest value) { }

	public void set_Survey1CriteriaMetNotification(Survey1CriteriaMetNotification value) { }

	public void set_TutorialPartCompleteNotification(TutorialPartCompleteNotification value) { }

	public void set_UpdateDeck(UpdateDeck value) { }

	public void set_UpdateInGameStatusNotification(UpdateInGameStatusNotification value) { }

	public void set_UpdateLobbyStateRequest(UpdateLobbyStateRequest value) { }

	public void set_ValidateJudgeLoginRequest(ValidateJudgeLoginRequest value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

