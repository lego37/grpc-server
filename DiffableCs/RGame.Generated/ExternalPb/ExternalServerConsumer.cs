namespace ExternalPb;

public sealed class ExternalServerConsumer : IMessage<ExternalServerConsumer>, IMessage, IEquatable<ExternalServerConsumer>, IDeepCloneable<ExternalServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ExternalServerConsumer <.cctor>b__89_0() { }

	}

	internal enum ExternalServerMessagesOneofCase
	{
		None = 0,
		SteamAuthenticationRequest = 10,
		SteamAddItemsRequest = 11,
		SteamGetUserInfoRequest = 12,
		SteamGetInventoryRequest = 13,
		SteamWipeAccountRequest = 14,
		ABetterChoiceGetUserExperimentsRequest = 15,
		ValidateJudgeLoginRequest = 16,
		JudgeTimingRequest = 17,
		JudgePayRequest = 18,
		ReportPayNotification = 19,
		GetSocialLinkRewardsRequest = 20,
		MarkSocialLinkDropsHandledRequest = 21,
		DebugCommandRequest = 22,
		MurGetSurveyStatusRequest = 23,
	}

	private static readonly MessageParser<ExternalServerConsumer> _parser; //Field offset: 0x0
	public const int MurGetSurveyStatusRequestFieldNumber = 23; //Field offset: 0x0
	public const int DebugCommandRequestFieldNumber = 22; //Field offset: 0x0
	public const int MarkSocialLinkDropsHandledRequestFieldNumber = 21; //Field offset: 0x0
	public const int GetSocialLinkRewardsRequestFieldNumber = 20; //Field offset: 0x0
	public const int ReportPayNotificationFieldNumber = 19; //Field offset: 0x0
	public const int JudgePayRequestFieldNumber = 18; //Field offset: 0x0
	public const int JudgeTimingRequestFieldNumber = 17; //Field offset: 0x0
	public const int ValidateJudgeLoginRequestFieldNumber = 16; //Field offset: 0x0
	public const int ABetterChoiceGetUserExperimentsRequestFieldNumber = 15; //Field offset: 0x0
	public const int SteamWipeAccountRequestFieldNumber = 14; //Field offset: 0x0
	public const int SteamGetInventoryRequestFieldNumber = 13; //Field offset: 0x0
	public const int SteamGetUserInfoRequestFieldNumber = 12; //Field offset: 0x0
	public const int SteamAddItemsRequestFieldNumber = 11; //Field offset: 0x0
	public const int SteamAuthenticationRequestFieldNumber = 10; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private object externalServerMessages_; //Field offset: 0x20
	private ExternalServerMessagesOneofCase externalServerMessagesCase_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public ABetterChoiceGetUserExperimentsRequest ABetterChoiceGetUserExperimentsRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugCommandRequest DebugCommandRequest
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
	public ExternalServerMessagesOneofCase ExternalServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetSocialLinkRewardsRequest GetSocialLinkRewardsRequest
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
	public JudgeTimingRequest JudgeTimingRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MarkSocialLinkDropsHandledRequest MarkSocialLinkDropsHandledRequest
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
	public MURGetSurveyStatusRequest MurGetSurveyStatusRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<ExternalServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ReportPayNotification ReportPayNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamAddItemsRequest SteamAddItemsRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamAuthenticationRequest SteamAuthenticationRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamGetInventoryRequest SteamGetInventoryRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamGetUserInfoRequest SteamGetUserInfoRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamWipeAccountRequest SteamWipeAccountRequest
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

	private static ExternalServerConsumer() { }

	[DebuggerNonUserCode]
	public ExternalServerConsumer() { }

	[DebuggerNonUserCode]
	public ExternalServerConsumer(ExternalServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearExternalServerMessages() { }

	[DebuggerNonUserCode]
	public override ExternalServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ExternalServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ABetterChoiceGetUserExperimentsRequest get_ABetterChoiceGetUserExperimentsRequest() { }

	public DebugCommandRequest get_DebugCommandRequest() { }

	public static MessageDescriptor get_Descriptor() { }

	public ExternalServerMessagesOneofCase get_ExternalServerMessagesCase() { }

	public GetSocialLinkRewardsRequest get_GetSocialLinkRewardsRequest() { }

	public JudgePayRequest get_JudgePayRequest() { }

	public JudgeTimingRequest get_JudgeTimingRequest() { }

	public MarkSocialLinkDropsHandledRequest get_MarkSocialLinkDropsHandledRequest() { }

	public MessageContext get_MessageContext() { }

	public MURGetSurveyStatusRequest get_MurGetSurveyStatusRequest() { }

	public static MessageParser<ExternalServerConsumer> get_Parser() { }

	public ReportPayNotification get_ReportPayNotification() { }

	public SteamAddItemsRequest get_SteamAddItemsRequest() { }

	public SteamAuthenticationRequest get_SteamAuthenticationRequest() { }

	public SteamGetInventoryRequest get_SteamGetInventoryRequest() { }

	public SteamGetUserInfoRequest get_SteamGetUserInfoRequest() { }

	public SteamWipeAccountRequest get_SteamWipeAccountRequest() { }

	public ValidateJudgeLoginRequest get_ValidateJudgeLoginRequest() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ExternalServerConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ABetterChoiceGetUserExperimentsRequest(ABetterChoiceGetUserExperimentsRequest value) { }

	public void set_DebugCommandRequest(DebugCommandRequest value) { }

	public void set_GetSocialLinkRewardsRequest(GetSocialLinkRewardsRequest value) { }

	public void set_JudgePayRequest(JudgePayRequest value) { }

	public void set_JudgeTimingRequest(JudgeTimingRequest value) { }

	public void set_MarkSocialLinkDropsHandledRequest(MarkSocialLinkDropsHandledRequest value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_MurGetSurveyStatusRequest(MURGetSurveyStatusRequest value) { }

	public void set_ReportPayNotification(ReportPayNotification value) { }

	public void set_SteamAddItemsRequest(SteamAddItemsRequest value) { }

	public void set_SteamAuthenticationRequest(SteamAuthenticationRequest value) { }

	public void set_SteamGetInventoryRequest(SteamGetInventoryRequest value) { }

	public void set_SteamGetUserInfoRequest(SteamGetUserInfoRequest value) { }

	public void set_SteamWipeAccountRequest(SteamWipeAccountRequest value) { }

	public void set_ValidateJudgeLoginRequest(ValidateJudgeLoginRequest value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

