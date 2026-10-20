namespace DataPb;

public sealed class DataServerConsumer : IMessage<DataServerConsumer>, IMessage, IEquatable<DataServerConsumer>, IDeepCloneable<DataServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DataServerConsumer <.cctor>b__155_0() { }

	}

	internal enum DataServerMessagesOneofCase
	{
		None = 0,
		CheckDataRequest = 10,
		ProfileFromSteamRequest = 11,
		ProfileRequest = 12,
		GetLastSessionRequest = 13,
		SaveDecksRequest = 14,
		SaveDeckRequest = 16,
		SaveSelectedDeckRequest = 17,
		GetPlayerRatingRequest = 18,
		SaveRatingRequest = 19,
		GetProgressionRequest = 20,
		SaveProgressionRequest = 21,
		SteamIdBlockRequest = 22,
		StartSessionRequest = 23,
		EndSessionNotification = 24,
		GetAccountFeatureFlagsRequest = 25,
		SaveAccountFeatureFlagsRequest = 26,
		GetEndOfGameRateMatchDependenciesRequest = 27,
		UpdateLastGameConnInfoRequest = 28,
		SaveCosmeticLoadoutRequest = 29,
		ClearLastGameConnInfoRequest = 30,
		SteamWipeAccountResponse = 31,
		LockProgressionRequest = 32,
		UnlockProgressionNotification = 33,
		GetEndOfGameProgressionDependenciesRequest = 34,
		UnlockSocialAccountLinkNotification = 35,
		GetAccountSocialLinkDataRequest = 36,
		UpdateAccountSocialLinkDataRequest = 37,
		SaveAccountSurveysCompletedRequest = 38,
	}

	private static readonly MessageParser<DataServerConsumer> _parser; //Field offset: 0x0
	public const int EndSessionNotificationFieldNumber = 24; //Field offset: 0x0
	public const int GetAccountFeatureFlagsRequestFieldNumber = 25; //Field offset: 0x0
	public const int SaveAccountFeatureFlagsRequestFieldNumber = 26; //Field offset: 0x0
	public const int GetEndOfGameRateMatchDependenciesRequestFieldNumber = 27; //Field offset: 0x0
	public const int UpdateLastGameConnInfoRequestFieldNumber = 28; //Field offset: 0x0
	public const int SaveCosmeticLoadoutRequestFieldNumber = 29; //Field offset: 0x0
	public const int ClearLastGameConnInfoRequestFieldNumber = 30; //Field offset: 0x0
	public const int SteamWipeAccountResponseFieldNumber = 31; //Field offset: 0x0
	public const int LockProgressionRequestFieldNumber = 32; //Field offset: 0x0
	public const int UnlockProgressionNotificationFieldNumber = 33; //Field offset: 0x0
	public const int GetEndOfGameProgressionDependenciesRequestFieldNumber = 34; //Field offset: 0x0
	public const int UnlockSocialAccountLinkNotificationFieldNumber = 35; //Field offset: 0x0
	public const int GetAccountSocialLinkDataRequestFieldNumber = 36; //Field offset: 0x0
	public const int UpdateAccountSocialLinkDataRequestFieldNumber = 37; //Field offset: 0x0
	public const int SaveAccountSurveysCompletedRequestFieldNumber = 38; //Field offset: 0x0
	public const int StartSessionRequestFieldNumber = 23; //Field offset: 0x0
	public const int SteamIdBlockRequestFieldNumber = 22; //Field offset: 0x0
	public const int SaveProgressionRequestFieldNumber = 21; //Field offset: 0x0
	public const int CheckDataRequestFieldNumber = 10; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 3; //Field offset: 0x0
	public const int GetProgressionRequestFieldNumber = 20; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ProfileRequestFieldNumber = 12; //Field offset: 0x0
	public const int ProfileFromSteamRequestFieldNumber = 11; //Field offset: 0x0
	public const int SaveDecksRequestFieldNumber = 14; //Field offset: 0x0
	public const int SaveDeckRequestFieldNumber = 16; //Field offset: 0x0
	public const int SaveSelectedDeckRequestFieldNumber = 17; //Field offset: 0x0
	public const int GetPlayerRatingRequestFieldNumber = 18; //Field offset: 0x0
	public const int SaveRatingRequestFieldNumber = 19; //Field offset: 0x0
	public const int GetLastSessionRequestFieldNumber = 13; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x28
	private object dataServerMessages_; //Field offset: 0x30
	private DataServerMessagesOneofCase dataServerMessagesCase_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public CheckDataRequest CheckDataRequest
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
	public DataServerMessagesOneofCase DataServerMessagesCase
	{
		 get { } //Length: 4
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
	public GetAccountSocialLinkDataRequest GetAccountSocialLinkDataRequest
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
	public static MessageParser<DataServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ProfileFromSteamRequest ProfileFromSteamRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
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
	public SteamWipeAccountResponse SteamWipeAccountResponse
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
	public UnlockSocialAccountLinkNotification UnlockSocialAccountLinkNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateAccountSocialLinkDataRequest UpdateAccountSocialLinkDataRequest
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

	private static DataServerConsumer() { }

	[DebuggerNonUserCode]
	public DataServerConsumer() { }

	[DebuggerNonUserCode]
	public DataServerConsumer(DataServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearDataServerMessages() { }

	[DebuggerNonUserCode]
	public override DataServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DataServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CheckDataRequest get_CheckDataRequest() { }

	public ClearLastGameConnectionInfoRequest get_ClearLastGameConnInfoRequest() { }

	public DataServerMessagesOneofCase get_DataServerMessagesCase() { }

	public static MessageDescriptor get_Descriptor() { }

	public EndSessionNotification get_EndSessionNotification() { }

	public Error get_Error() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public GetAccountFeatureFlagsRequest get_GetAccountFeatureFlagsRequest() { }

	public GetAccountSocialLinkDataRequest get_GetAccountSocialLinkDataRequest() { }

	public GetEndOfGameProgressionDependenciesRequest get_GetEndOfGameProgressionDependenciesRequest() { }

	public GetEndOfGameRateMatchDependenciesRequest get_GetEndOfGameRateMatchDependenciesRequest() { }

	public GetLastSessionRequest get_GetLastSessionRequest() { }

	public GetPlayerRatingRequest get_GetPlayerRatingRequest() { }

	public GetProgressionRequest get_GetProgressionRequest() { }

	public LockProgressionRequest get_LockProgressionRequest() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<DataServerConsumer> get_Parser() { }

	public ProfileFromSteamRequest get_ProfileFromSteamRequest() { }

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

	public SteamWipeAccountResponse get_SteamWipeAccountResponse() { }

	public UnlockProgressionNotification get_UnlockProgressionNotification() { }

	public UnlockSocialAccountLinkNotification get_UnlockSocialAccountLinkNotification() { }

	public UpdateAccountSocialLinkDataRequest get_UpdateAccountSocialLinkDataRequest() { }

	public UpdateLastGameConnectionInfoRequest get_UpdateLastGameConnInfoRequest() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DataServerConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CheckDataRequest(CheckDataRequest value) { }

	public void set_ClearLastGameConnInfoRequest(ClearLastGameConnectionInfoRequest value) { }

	public void set_EndSessionNotification(EndSessionNotification value) { }

	public void set_Error(Error value) { }

	public void set_GetAccountFeatureFlagsRequest(GetAccountFeatureFlagsRequest value) { }

	public void set_GetAccountSocialLinkDataRequest(GetAccountSocialLinkDataRequest value) { }

	public void set_GetEndOfGameProgressionDependenciesRequest(GetEndOfGameProgressionDependenciesRequest value) { }

	public void set_GetEndOfGameRateMatchDependenciesRequest(GetEndOfGameRateMatchDependenciesRequest value) { }

	public void set_GetLastSessionRequest(GetLastSessionRequest value) { }

	public void set_GetPlayerRatingRequest(GetPlayerRatingRequest value) { }

	public void set_GetProgressionRequest(GetProgressionRequest value) { }

	public void set_LockProgressionRequest(LockProgressionRequest value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProfileFromSteamRequest(ProfileFromSteamRequest value) { }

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

	public void set_SteamWipeAccountResponse(SteamWipeAccountResponse value) { }

	public void set_UnlockProgressionNotification(UnlockProgressionNotification value) { }

	public void set_UnlockSocialAccountLinkNotification(UnlockSocialAccountLinkNotification value) { }

	public void set_UpdateAccountSocialLinkDataRequest(UpdateAccountSocialLinkDataRequest value) { }

	public void set_UpdateLastGameConnInfoRequest(UpdateLastGameConnectionInfoRequest value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

