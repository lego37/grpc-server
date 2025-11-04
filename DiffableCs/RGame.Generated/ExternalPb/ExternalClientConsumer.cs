namespace ExternalPb;

public sealed class ExternalClientConsumer : IMessage<ExternalClientConsumer>, IMessage, IEquatable<ExternalClientConsumer>, IDeepCloneable<ExternalClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ExternalClientConsumer <.cctor>b__90_0() { }

	}

	internal enum ExternalClientMessagesOneofCase
	{
		None = 0,
		SteamAuthenticationResponse = 10,
		SteamAddItemsResponse = 11,
		SteamGetUserInfoResponse = 12,
		SteamGetInventoryResponse = 13,
		SteamWipeAccountResponse = 14,
		ABetterChoiceGetUserExperimentsResponse = 15,
		ValidateJudgeLoginResponse = 16,
		JudgeTimingResponse = 17,
		JudgePayResponse = 18,
		GetSocialLinkRewardsResponse = 19,
		MarkSocialLinkDropsHandledResponse = 20,
		DebugCommandResponse = 21,
		MurGetSurveyStatusResponse = 22,
	}

	private static readonly MessageParser<ExternalClientConsumer> _parser; //Field offset: 0x0
	public const int MurGetSurveyStatusResponseFieldNumber = 22; //Field offset: 0x0
	public const int DebugCommandResponseFieldNumber = 21; //Field offset: 0x0
	public const int MarkSocialLinkDropsHandledResponseFieldNumber = 20; //Field offset: 0x0
	public const int GetSocialLinkRewardsResponseFieldNumber = 19; //Field offset: 0x0
	public const int JudgePayResponseFieldNumber = 18; //Field offset: 0x0
	public const int JudgeTimingResponseFieldNumber = 17; //Field offset: 0x0
	public const int ValidateJudgeLoginResponseFieldNumber = 16; //Field offset: 0x0
	public const int ABetterChoiceGetUserExperimentsResponseFieldNumber = 15; //Field offset: 0x0
	public const int SteamWipeAccountResponseFieldNumber = 14; //Field offset: 0x0
	public const int SteamGetUserInfoResponseFieldNumber = 12; //Field offset: 0x0
	public const int SteamAddItemsResponseFieldNumber = 11; //Field offset: 0x0
	public const int SteamAuthenticationResponseFieldNumber = 10; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int SteamGetInventoryResponseFieldNumber = 13; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object externalClientMessages_; //Field offset: 0x28
	private ExternalClientMessagesOneofCase externalClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public ABetterChoiceGetUserExperimentsResponse ABetterChoiceGetUserExperimentsResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugCommandResponse DebugCommandResponse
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
	public ExternalClientMessagesOneofCase ExternalClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetSocialLinkRewardsResponse GetSocialLinkRewardsResponse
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
	public JudgeTimingResponse JudgeTimingResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MarkSocialLinkDropsHandledResponse MarkSocialLinkDropsHandledResponse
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
	public MURGetSurveyStatusResponse MurGetSurveyStatusResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<ExternalClientConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SteamAddItemsResponse SteamAddItemsResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamAuthenticationResponse SteamAuthenticationResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamGetInventoryResponse SteamGetInventoryResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamGetUserInfoResponse SteamGetUserInfoResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamWipeAccountResponse SteamWipeAccountResponse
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

	private static ExternalClientConsumer() { }

	[DebuggerNonUserCode]
	public ExternalClientConsumer() { }

	[DebuggerNonUserCode]
	public ExternalClientConsumer(ExternalClientConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearExternalClientMessages() { }

	[DebuggerNonUserCode]
	public override ExternalClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ExternalClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ABetterChoiceGetUserExperimentsResponse get_ABetterChoiceGetUserExperimentsResponse() { }

	public DebugCommandResponse get_DebugCommandResponse() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public ExternalClientMessagesOneofCase get_ExternalClientMessagesCase() { }

	public GetSocialLinkRewardsResponse get_GetSocialLinkRewardsResponse() { }

	public JudgePayResponse get_JudgePayResponse() { }

	public JudgeTimingResponse get_JudgeTimingResponse() { }

	public MarkSocialLinkDropsHandledResponse get_MarkSocialLinkDropsHandledResponse() { }

	public MessageContext get_MessageContext() { }

	public MURGetSurveyStatusResponse get_MurGetSurveyStatusResponse() { }

	public static MessageParser<ExternalClientConsumer> get_Parser() { }

	public SteamAddItemsResponse get_SteamAddItemsResponse() { }

	public SteamAuthenticationResponse get_SteamAuthenticationResponse() { }

	public SteamGetInventoryResponse get_SteamGetInventoryResponse() { }

	public SteamGetUserInfoResponse get_SteamGetUserInfoResponse() { }

	public SteamWipeAccountResponse get_SteamWipeAccountResponse() { }

	public ValidateJudgeLoginResponse get_ValidateJudgeLoginResponse() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ExternalClientConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ABetterChoiceGetUserExperimentsResponse(ABetterChoiceGetUserExperimentsResponse value) { }

	public void set_DebugCommandResponse(DebugCommandResponse value) { }

	public void set_Error(Error value) { }

	public void set_GetSocialLinkRewardsResponse(GetSocialLinkRewardsResponse value) { }

	public void set_JudgePayResponse(JudgePayResponse value) { }

	public void set_JudgeTimingResponse(JudgeTimingResponse value) { }

	public void set_MarkSocialLinkDropsHandledResponse(MarkSocialLinkDropsHandledResponse value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_MurGetSurveyStatusResponse(MURGetSurveyStatusResponse value) { }

	public void set_SteamAddItemsResponse(SteamAddItemsResponse value) { }

	public void set_SteamAuthenticationResponse(SteamAuthenticationResponse value) { }

	public void set_SteamGetInventoryResponse(SteamGetInventoryResponse value) { }

	public void set_SteamGetUserInfoResponse(SteamGetUserInfoResponse value) { }

	public void set_SteamWipeAccountResponse(SteamWipeAccountResponse value) { }

	public void set_ValidateJudgeLoginResponse(ValidateJudgeLoginResponse value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

