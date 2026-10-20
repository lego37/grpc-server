namespace PartyPb;

public sealed class PartyClientConsumer : IMessage<PartyClientConsumer>, IMessage, IEquatable<PartyClientConsumer>, IDeepCloneable<PartyClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyClientConsumer <.cctor>b__122_0() { }

	}

	internal enum PartyClientMessagesOneofCase
	{
		None = 0,
		InvitePlayerToPartyResponse = 10,
		CancelInviteToPartyResponse = 11,
		PartyInviteUpdateNotification = 12,
		PartyInviteRequestNotification = 13,
		PartyInviteReplyResponse = 14,
		PartyDisbandedNotification = 15,
		PartyTryInviteRequest = 16,
		MatchmakingQueueUpdate = 17,
		ConnectedHandshakeNotification = 18,
		TerminatePreviousSessionRequest = 19,
		TerminatePreviousSessionReponse = 20,
		CustomGameCreatedNotification = 21,
		CreateLobbyResponse = 22,
		UpdateLobbyStateResponse = 23,
		LobbyStateNotification = 24,
		LobbyClosedNotification = 25,
		DebugCommandNotification = 26,
		ProbeConnectionNotification = 27,
		InventoryCheckRequest = 28,
		InventoryCheckResponse = 29,
		PlayerShouldCheckForNewQuestsNotification = 30,
	}

	private static readonly MessageParser<PartyClientConsumer> _parser; //Field offset: 0x0
	public const int PlayerShouldCheckForNewQuestsNotificationFieldNumber = 30; //Field offset: 0x0
	public const int InventoryCheckResponseFieldNumber = 29; //Field offset: 0x0
	public const int InventoryCheckRequestFieldNumber = 28; //Field offset: 0x0
	public const int ProbeConnectionNotificationFieldNumber = 27; //Field offset: 0x0
	public const int DebugCommandNotificationFieldNumber = 26; //Field offset: 0x0
	public const int LobbyClosedNotificationFieldNumber = 25; //Field offset: 0x0
	public const int LobbyStateNotificationFieldNumber = 24; //Field offset: 0x0
	public const int UpdateLobbyStateResponseFieldNumber = 23; //Field offset: 0x0
	public const int CreateLobbyResponseFieldNumber = 22; //Field offset: 0x0
	public const int CustomGameCreatedNotificationFieldNumber = 21; //Field offset: 0x0
	public const int TerminatePreviousSessionReponseFieldNumber = 20; //Field offset: 0x0
	public const int TerminatePreviousSessionRequestFieldNumber = 19; //Field offset: 0x0
	public const int ConnectedHandshakeNotificationFieldNumber = 18; //Field offset: 0x0
	public const int PartyTryInviteRequestFieldNumber = 16; //Field offset: 0x0
	public const int PartyDisbandedNotificationFieldNumber = 15; //Field offset: 0x0
	public const int PartyInviteReplyResponseFieldNumber = 14; //Field offset: 0x0
	public const int PartyInviteRequestNotificationFieldNumber = 13; //Field offset: 0x0
	public const int PartyInviteUpdateNotificationFieldNumber = 12; //Field offset: 0x0
	public const int CancelInviteToPartyResponseFieldNumber = 11; //Field offset: 0x0
	public const int InvitePlayerToPartyResponseFieldNumber = 10; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int MatchmakingQueueUpdateFieldNumber = 17; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object partyClientMessages_; //Field offset: 0x28
	private PartyClientMessagesOneofCase partyClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public CancelInviteToPartyResponse CancelInviteToPartyResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ConnectedHandshakeNotification ConnectedHandshakeNotification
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
	public DebugCommandNotification DebugCommandNotification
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
	public Error Error
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public InventoryCheckRequest InventoryCheckRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public InventoryCheckResponse InventoryCheckResponse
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
	public static MessageParser<PartyClientConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PartyClientMessagesOneofCase PartyClientMessagesCase
	{
		 get { } //Length: 4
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
	public PartyTryInviteRequest PartyTryInviteRequest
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
	public PlayerShouldCheckForNewQuestsNotification PlayerShouldCheckForNewQuestsNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ProbeConnectionNotification ProbeConnectionNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public TerminatePreviousSessionResponse TerminatePreviousSessionReponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public TerminatePreviousSessionRequest TerminatePreviousSessionRequest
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

	private static PartyClientConsumer() { }

	[DebuggerNonUserCode]
	public PartyClientConsumer() { }

	[DebuggerNonUserCode]
	public PartyClientConsumer(PartyClientConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearPartyClientMessages() { }

	[DebuggerNonUserCode]
	public override PartyClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CancelInviteToPartyResponse get_CancelInviteToPartyResponse() { }

	public ConnectedHandshakeNotification get_ConnectedHandshakeNotification() { }

	public CreateLobbyResponse get_CreateLobbyResponse() { }

	public CustomGameCreatedNotification get_CustomGameCreatedNotification() { }

	public DebugCommandNotification get_DebugCommandNotification() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public InventoryCheckRequest get_InventoryCheckRequest() { }

	public InventoryCheckResponse get_InventoryCheckResponse() { }

	public InvitePlayerToPartyResponse get_InvitePlayerToPartyResponse() { }

	public LobbyClosedNotification get_LobbyClosedNotification() { }

	public LobbyStateNotification get_LobbyStateNotification() { }

	public MatchmakingQueueUpdate get_MatchmakingQueueUpdate() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<PartyClientConsumer> get_Parser() { }

	public PartyClientMessagesOneofCase get_PartyClientMessagesCase() { }

	public PartyDisbandedNotification get_PartyDisbandedNotification() { }

	public PartyInviteReplyResponse get_PartyInviteReplyResponse() { }

	public PartyInviteRequestNotification get_PartyInviteRequestNotification() { }

	public PartyInviteUpdateNotification get_PartyInviteUpdateNotification() { }

	public PartyTryInviteRequest get_PartyTryInviteRequest() { }

	public PlayerShouldCheckForNewQuestsNotification get_PlayerShouldCheckForNewQuestsNotification() { }

	public ProbeConnectionNotification get_ProbeConnectionNotification() { }

	public TerminatePreviousSessionResponse get_TerminatePreviousSessionReponse() { }

	public TerminatePreviousSessionRequest get_TerminatePreviousSessionRequest() { }

	public UpdateLobbyStateResponse get_UpdateLobbyStateResponse() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyClientConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CancelInviteToPartyResponse(CancelInviteToPartyResponse value) { }

	public void set_ConnectedHandshakeNotification(ConnectedHandshakeNotification value) { }

	public void set_CreateLobbyResponse(CreateLobbyResponse value) { }

	public void set_CustomGameCreatedNotification(CustomGameCreatedNotification value) { }

	public void set_DebugCommandNotification(DebugCommandNotification value) { }

	public void set_Error(Error value) { }

	public void set_InventoryCheckRequest(InventoryCheckRequest value) { }

	public void set_InventoryCheckResponse(InventoryCheckResponse value) { }

	public void set_InvitePlayerToPartyResponse(InvitePlayerToPartyResponse value) { }

	public void set_LobbyClosedNotification(LobbyClosedNotification value) { }

	public void set_LobbyStateNotification(LobbyStateNotification value) { }

	public void set_MatchmakingQueueUpdate(MatchmakingQueueUpdate value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_PartyDisbandedNotification(PartyDisbandedNotification value) { }

	public void set_PartyInviteReplyResponse(PartyInviteReplyResponse value) { }

	public void set_PartyInviteRequestNotification(PartyInviteRequestNotification value) { }

	public void set_PartyInviteUpdateNotification(PartyInviteUpdateNotification value) { }

	public void set_PartyTryInviteRequest(PartyTryInviteRequest value) { }

	public void set_PlayerShouldCheckForNewQuestsNotification(PlayerShouldCheckForNewQuestsNotification value) { }

	public void set_ProbeConnectionNotification(ProbeConnectionNotification value) { }

	public void set_TerminatePreviousSessionReponse(TerminatePreviousSessionResponse value) { }

	public void set_TerminatePreviousSessionRequest(TerminatePreviousSessionRequest value) { }

	public void set_UpdateLobbyStateResponse(UpdateLobbyStateResponse value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

