namespace PartyPb;

public sealed class PartyServerConsumer : IMessage<PartyServerConsumer>, IMessage, IEquatable<PartyServerConsumer>, IDeepCloneable<PartyServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyServerConsumer <.cctor>b__102_0() { }

	}

	internal enum PartyServerMessagesOneofCase
	{
		None = 0,
		InvitePlayerToPartyRequest = 10,
		CancelInviteToPartyRequest = 11,
		PartyInviteReplyRequest = 12,
		JoinMatchmakingQueueAsParty = 13,
		DisbandPartyNotification = 14,
		PartyTryInviteResponse = 15,
		ConnectedHandshakeNotification = 16,
		TerminatePreviousSessionRequest = 17,
		TerminatePreviousSessionReponse = 18,
		CreateLobbyRequest = 19,
		UpdateLobbyStateRequest = 20,
		DebugCommandNotification = 21,
		ProbeConnectionNotification = 22,
		InventoryCheckRequest = 23,
		InventoryCheckResponse = 24,
		PlayerShouldCheckForNewQuestsNotification = 25,
	}

	private static readonly MessageParser<PartyServerConsumer> _parser; //Field offset: 0x0
	public const int PlayerShouldCheckForNewQuestsNotificationFieldNumber = 25; //Field offset: 0x0
	public const int InventoryCheckResponseFieldNumber = 24; //Field offset: 0x0
	public const int InventoryCheckRequestFieldNumber = 23; //Field offset: 0x0
	public const int ProbeConnectionNotificationFieldNumber = 22; //Field offset: 0x0
	public const int DebugCommandNotificationFieldNumber = 21; //Field offset: 0x0
	public const int UpdateLobbyStateRequestFieldNumber = 20; //Field offset: 0x0
	public const int CreateLobbyRequestFieldNumber = 19; //Field offset: 0x0
	public const int TerminatePreviousSessionReponseFieldNumber = 18; //Field offset: 0x0
	public const int TerminatePreviousSessionRequestFieldNumber = 17; //Field offset: 0x0
	public const int ConnectedHandshakeNotificationFieldNumber = 16; //Field offset: 0x0
	public const int PartyTryInviteResponseFieldNumber = 15; //Field offset: 0x0
	public const int DisbandPartyNotificationFieldNumber = 14; //Field offset: 0x0
	public const int JoinMatchmakingQueueAsPartyFieldNumber = 13; //Field offset: 0x0
	public const int PartyInviteReplyRequestFieldNumber = 12; //Field offset: 0x0
	public const int CancelInviteToPartyRequestFieldNumber = 11; //Field offset: 0x0
	public const int InvitePlayerToPartyRequestFieldNumber = 10; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object partyServerMessages_; //Field offset: 0x28
	private PartyServerMessagesOneofCase partyServerMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public CancelInviteToPartyRequest CancelInviteToPartyRequest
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
	public InvitePlayerToPartyRequest InvitePlayerToPartyRequest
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
	public MessageContext MessageContext
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<PartyServerConsumer> Parser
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
	public PartyServerMessagesOneofCase PartyServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PartyTryInviteResponse PartyTryInviteResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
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
	public UpdateLobbyStateRequest UpdateLobbyStateRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static PartyServerConsumer() { }

	[DebuggerNonUserCode]
	public PartyServerConsumer() { }

	[DebuggerNonUserCode]
	public PartyServerConsumer(PartyServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearPartyServerMessages() { }

	[DebuggerNonUserCode]
	public override PartyServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CancelInviteToPartyRequest get_CancelInviteToPartyRequest() { }

	public ConnectedHandshakeNotification get_ConnectedHandshakeNotification() { }

	public CreateLobbyRequest get_CreateLobbyRequest() { }

	public DebugCommandNotification get_DebugCommandNotification() { }

	public static MessageDescriptor get_Descriptor() { }

	public DisbandPartyNotification get_DisbandPartyNotification() { }

	public Error get_Error() { }

	public InventoryCheckRequest get_InventoryCheckRequest() { }

	public InventoryCheckResponse get_InventoryCheckResponse() { }

	public InvitePlayerToPartyRequest get_InvitePlayerToPartyRequest() { }

	public JoinMatchmakingQueueAsParty get_JoinMatchmakingQueueAsParty() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<PartyServerConsumer> get_Parser() { }

	public PartyInviteReplyRequest get_PartyInviteReplyRequest() { }

	public PartyServerMessagesOneofCase get_PartyServerMessagesCase() { }

	public PartyTryInviteResponse get_PartyTryInviteResponse() { }

	public PlayerShouldCheckForNewQuestsNotification get_PlayerShouldCheckForNewQuestsNotification() { }

	public ProbeConnectionNotification get_ProbeConnectionNotification() { }

	public TerminatePreviousSessionResponse get_TerminatePreviousSessionReponse() { }

	public TerminatePreviousSessionRequest get_TerminatePreviousSessionRequest() { }

	public UpdateLobbyStateRequest get_UpdateLobbyStateRequest() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyServerConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CancelInviteToPartyRequest(CancelInviteToPartyRequest value) { }

	public void set_ConnectedHandshakeNotification(ConnectedHandshakeNotification value) { }

	public void set_CreateLobbyRequest(CreateLobbyRequest value) { }

	public void set_DebugCommandNotification(DebugCommandNotification value) { }

	public void set_DisbandPartyNotification(DisbandPartyNotification value) { }

	public void set_Error(Error value) { }

	public void set_InventoryCheckRequest(InventoryCheckRequest value) { }

	public void set_InventoryCheckResponse(InventoryCheckResponse value) { }

	public void set_InvitePlayerToPartyRequest(InvitePlayerToPartyRequest value) { }

	public void set_JoinMatchmakingQueueAsParty(JoinMatchmakingQueueAsParty value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_PartyInviteReplyRequest(PartyInviteReplyRequest value) { }

	public void set_PartyTryInviteResponse(PartyTryInviteResponse value) { }

	public void set_PlayerShouldCheckForNewQuestsNotification(PlayerShouldCheckForNewQuestsNotification value) { }

	public void set_ProbeConnectionNotification(ProbeConnectionNotification value) { }

	public void set_TerminatePreviousSessionReponse(TerminatePreviousSessionResponse value) { }

	public void set_TerminatePreviousSessionRequest(TerminatePreviousSessionRequest value) { }

	public void set_UpdateLobbyStateRequest(UpdateLobbyStateRequest value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

