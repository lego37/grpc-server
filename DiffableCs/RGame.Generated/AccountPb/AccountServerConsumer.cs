namespace AccountPb;

public sealed class AccountServerConsumer : IMessage<AccountServerConsumer>, IMessage, IEquatable<AccountServerConsumer>, IDeepCloneable<AccountServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AccountServerConsumer <.cctor>b__139_0() { }

	}

	internal enum AccountServerMessagesOneofCase
	{
		None = 0,
		StartSessionRequest = 10,
		ProfileRequest = 11,
		SaveDecksRequest = 12,
		SaveDeckRequest = 14,
		SaveSelectedDeckRequest = 15,
		GetPlayerRatingRequest = 16,
		SaveRatingRequest = 17,
		GetProgressionRequest = 18,
		SaveProgressionRequest = 19,
		SteamIdBlockRequest = 20,
		GetLastSessionRequest = 21,
		EndSessionNotification = 22,
		GetAccountFeatureFlagsRequest = 23,
		SaveAccountFeatureFlagsRequest = 24,
		GetEndOfGameRateMatchDependenciesRequest = 25,
		UpdateLastGameConnInfoRequest = 26,
		SaveCosmeticLoadoutRequest = 27,
		ClearLastGameConnInfoRequest = 28,
		LockProgressionRequest = 29,
		UnlockProgressionNotification = 30,
		GetEndOfGameProgressionDependenciesRequest = 31,
		GetSocialLinkRewardsRequest = 32,
		DebugCommandRequest = 33,
		SaveAccountSurveysCompletedRequest = 34,
	}

	private static readonly MessageParser<AccountServerConsumer> _parser; //Field offset: 0x0
	public const int SaveAccountSurveysCompletedRequestFieldNumber = 34; //Field offset: 0x0
	public const int DebugCommandRequestFieldNumber = 33; //Field offset: 0x0
	public const int GetSocialLinkRewardsRequestFieldNumber = 32; //Field offset: 0x0
	public const int GetEndOfGameProgressionDependenciesRequestFieldNumber = 31; //Field offset: 0x0
	public const int UnlockProgressionNotificationFieldNumber = 30; //Field offset: 0x0
	public const int LockProgressionRequestFieldNumber = 29; //Field offset: 0x0
	public const int ClearLastGameConnInfoRequestFieldNumber = 28; //Field offset: 0x0
	public const int SaveCosmeticLoadoutRequestFieldNumber = 27; //Field offset: 0x0
	public const int UpdateLastGameConnInfoRequestFieldNumber = 26; //Field offset: 0x0
	public const int GetEndOfGameRateMatchDependenciesRequestFieldNumber = 25; //Field offset: 0x0
	public const int SaveAccountFeatureFlagsRequestFieldNumber = 24; //Field offset: 0x0
	public const int GetAccountFeatureFlagsRequestFieldNumber = 23; //Field offset: 0x0
	public const int EndSessionNotificationFieldNumber = 22; //Field offset: 0x0
	public const int GetLastSessionRequestFieldNumber = 21; //Field offset: 0x0
	public const int SteamIdBlockRequestFieldNumber = 20; //Field offset: 0x0
	public const int SaveProgressionRequestFieldNumber = 19; //Field offset: 0x0
	public const int SaveRatingRequestFieldNumber = 17; //Field offset: 0x0
	public const int GetPlayerRatingRequestFieldNumber = 16; //Field offset: 0x0
	public const int SaveSelectedDeckRequestFieldNumber = 15; //Field offset: 0x0
	public const int SaveDeckRequestFieldNumber = 14; //Field offset: 0x0
	public const int SaveDecksRequestFieldNumber = 12; //Field offset: 0x0
	public const int ProfileRequestFieldNumber = 11; //Field offset: 0x0
	public const int StartSessionRequestFieldNumber = 10; //Field offset: 0x0
	public const int GetProgressionRequestFieldNumber = 18; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 3; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x28
	private object accountServerMessages_; //Field offset: 0x30
	private AccountServerMessagesOneofCase accountServerMessagesCase_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public AccountServerMessagesOneofCase AccountServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ClearLastGameConnectionInfoRequest ClearLastGameConnInfoRequest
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
	public EndSessionNotification EndSessionNotification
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
	public RepeatedField<ABetterChoiceExperiment> Experiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public GetAccountFeatureFlagsRequest GetAccountFeatureFlagsRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetEndOfGameProgressionDependenciesRequest GetEndOfGameProgressionDependenciesRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetEndOfGameRateMatchDependenciesRequest GetEndOfGameRateMatchDependenciesRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetLastSessionRequest GetLastSessionRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetPlayerRatingRequest GetPlayerRatingRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetProgressionRequest GetProgressionRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetSocialLinkRewardsRequest GetSocialLinkRewardsRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LockProgressionRequest LockProgressionRequest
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
	public static MessageParser<AccountServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ProfileRequest ProfileRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveAccountFeatureFlagsRequest SaveAccountFeatureFlagsRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveAccountSurveysCompletedRequest SaveAccountSurveysCompletedRequest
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
	public SaveProgressionRequest SaveProgressionRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveRatingRequest SaveRatingRequest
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
	public StartSessionRequest StartSessionRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamIdBlockRequest SteamIdBlockRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UnlockProgressionNotification UnlockProgressionNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateLastGameConnectionInfoRequest UpdateLastGameConnInfoRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static AccountServerConsumer() { }

	[DebuggerNonUserCode]
	public AccountServerConsumer() { }

	[DebuggerNonUserCode]
	public AccountServerConsumer(AccountServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearAccountServerMessages() { }

	[DebuggerNonUserCode]
	public override AccountServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AccountServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AccountServerMessagesOneofCase get_AccountServerMessagesCase() { }

	public ClearLastGameConnectionInfoRequest get_ClearLastGameConnInfoRequest() { }

	public DebugCommandRequest get_DebugCommandRequest() { }

	public static MessageDescriptor get_Descriptor() { }

	public EndSessionNotification get_EndSessionNotification() { }

	public Error get_Error() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public GetAccountFeatureFlagsRequest get_GetAccountFeatureFlagsRequest() { }

	public GetEndOfGameProgressionDependenciesRequest get_GetEndOfGameProgressionDependenciesRequest() { }

	public GetEndOfGameRateMatchDependenciesRequest get_GetEndOfGameRateMatchDependenciesRequest() { }

	public GetLastSessionRequest get_GetLastSessionRequest() { }

	public GetPlayerRatingRequest get_GetPlayerRatingRequest() { }

	public GetProgressionRequest get_GetProgressionRequest() { }

	public GetSocialLinkRewardsRequest get_GetSocialLinkRewardsRequest() { }

	public LockProgressionRequest get_LockProgressionRequest() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<AccountServerConsumer> get_Parser() { }

	public ProfileRequest get_ProfileRequest() { }

	public SaveAccountFeatureFlagsRequest get_SaveAccountFeatureFlagsRequest() { }

	public SaveAccountSurveysCompletedRequest get_SaveAccountSurveysCompletedRequest() { }

	public SaveCosmeticLoadoutRequest get_SaveCosmeticLoadoutRequest() { }

	public SaveDeckRequest get_SaveDeckRequest() { }

	public SaveDecksRequest get_SaveDecksRequest() { }

	public SaveProgressionRequest get_SaveProgressionRequest() { }

	public SaveRatingRequest get_SaveRatingRequest() { }

	public SaveSelectedDeckRequest get_SaveSelectedDeckRequest() { }

	public StartSessionRequest get_StartSessionRequest() { }

	public SteamIdBlockRequest get_SteamIdBlockRequest() { }

	public UnlockProgressionNotification get_UnlockProgressionNotification() { }

	public UpdateLastGameConnectionInfoRequest get_UpdateLastGameConnInfoRequest() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AccountServerConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ClearLastGameConnInfoRequest(ClearLastGameConnectionInfoRequest value) { }

	public void set_DebugCommandRequest(DebugCommandRequest value) { }

	public void set_EndSessionNotification(EndSessionNotification value) { }

	public void set_Error(Error value) { }

	public void set_GetAccountFeatureFlagsRequest(GetAccountFeatureFlagsRequest value) { }

	public void set_GetEndOfGameProgressionDependenciesRequest(GetEndOfGameProgressionDependenciesRequest value) { }

	public void set_GetEndOfGameRateMatchDependenciesRequest(GetEndOfGameRateMatchDependenciesRequest value) { }

	public void set_GetLastSessionRequest(GetLastSessionRequest value) { }

	public void set_GetPlayerRatingRequest(GetPlayerRatingRequest value) { }

	public void set_GetProgressionRequest(GetProgressionRequest value) { }

	public void set_GetSocialLinkRewardsRequest(GetSocialLinkRewardsRequest value) { }

	public void set_LockProgressionRequest(LockProgressionRequest value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProfileRequest(ProfileRequest value) { }

	public void set_SaveAccountFeatureFlagsRequest(SaveAccountFeatureFlagsRequest value) { }

	public void set_SaveAccountSurveysCompletedRequest(SaveAccountSurveysCompletedRequest value) { }

	public void set_SaveCosmeticLoadoutRequest(SaveCosmeticLoadoutRequest value) { }

	public void set_SaveDeckRequest(SaveDeckRequest value) { }

	public void set_SaveDecksRequest(SaveDecksRequest value) { }

	public void set_SaveProgressionRequest(SaveProgressionRequest value) { }

	public void set_SaveRatingRequest(SaveRatingRequest value) { }

	public void set_SaveSelectedDeckRequest(SaveSelectedDeckRequest value) { }

	public void set_StartSessionRequest(StartSessionRequest value) { }

	public void set_SteamIdBlockRequest(SteamIdBlockRequest value) { }

	public void set_UnlockProgressionNotification(UnlockProgressionNotification value) { }

	public void set_UpdateLastGameConnInfoRequest(UpdateLastGameConnectionInfoRequest value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

