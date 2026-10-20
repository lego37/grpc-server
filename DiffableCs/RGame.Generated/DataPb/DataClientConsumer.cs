namespace DataPb;

public sealed class DataClientConsumer : IMessage<DataClientConsumer>, IMessage, IEquatable<DataClientConsumer>, IDeepCloneable<DataClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DataClientConsumer <.cctor>b__130_0() { }

	}

	internal enum DataClientMessagesOneofCase
	{
		None = 0,
		CheckDataResponse = 10,
		ProfileResponse = 11,
		GetLastSessionResponse = 12,
		SaveDecksResponse = 13,
		SaveDeckResponse = 15,
		GetPlayerRatingResponse = 16,
		SaveRatingResponse = 17,
		GetProgressionResponse = 18,
		SaveProgressionResponse = 19,
		SteamIdBlockResponse = 20,
		StartSessionResponse = 22,
		GetAccountFeatureFlagsResponse = 23,
		SaveAccountFeatureFlagsResponse = 24,
		GetEndOfGameRateMatchDependenciesResponse = 25,
		UpdateLastGameConnInfoResponse = 26,
		SaveCosmeticLoadoutResponse = 27,
		ClearLastGameConnInfoResponse = 28,
		SteamWipeAccountRequest = 29,
		LockProgressionResponse = 30,
		GetEndOfGameProgressionDependenciesResponse = 31,
		GetAccountSocialLinkDataResponse = 32,
		UpdateAccountSocialLinkDataResponse = 33,
		SaveAccountSurveysCompletedResponse = 34,
	}

	private static readonly MessageParser<DataClientConsumer> _parser; //Field offset: 0x0
	public const int SaveAccountSurveysCompletedResponseFieldNumber = 34; //Field offset: 0x0
	public const int UpdateAccountSocialLinkDataResponseFieldNumber = 33; //Field offset: 0x0
	public const int GetAccountSocialLinkDataResponseFieldNumber = 32; //Field offset: 0x0
	public const int GetEndOfGameProgressionDependenciesResponseFieldNumber = 31; //Field offset: 0x0
	public const int LockProgressionResponseFieldNumber = 30; //Field offset: 0x0
	public const int SteamWipeAccountRequestFieldNumber = 29; //Field offset: 0x0
	public const int ClearLastGameConnInfoResponseFieldNumber = 28; //Field offset: 0x0
	public const int SaveCosmeticLoadoutResponseFieldNumber = 27; //Field offset: 0x0
	public const int UpdateLastGameConnInfoResponseFieldNumber = 26; //Field offset: 0x0
	public const int GetEndOfGameRateMatchDependenciesResponseFieldNumber = 25; //Field offset: 0x0
	public const int SaveAccountFeatureFlagsResponseFieldNumber = 24; //Field offset: 0x0
	public const int GetAccountFeatureFlagsResponseFieldNumber = 23; //Field offset: 0x0
	public const int StartSessionResponseFieldNumber = 22; //Field offset: 0x0
	public const int SteamIdBlockResponseFieldNumber = 20; //Field offset: 0x0
	public const int GetProgressionResponseFieldNumber = 18; //Field offset: 0x0
	public const int SaveRatingResponseFieldNumber = 17; //Field offset: 0x0
	public const int GetPlayerRatingResponseFieldNumber = 16; //Field offset: 0x0
	public const int SaveDeckResponseFieldNumber = 15; //Field offset: 0x0
	public const int SaveDecksResponseFieldNumber = 13; //Field offset: 0x0
	public const int GetLastSessionResponseFieldNumber = 12; //Field offset: 0x0
	public const int ProfileResponseFieldNumber = 11; //Field offset: 0x0
	public const int CheckDataResponseFieldNumber = 10; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int SaveProgressionResponseFieldNumber = 19; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object dataClientMessages_; //Field offset: 0x28
	private DataClientMessagesOneofCase dataClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public CheckDataResponse CheckDataResponse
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
	public DataClientMessagesOneofCase DataClientMessagesCase
	{
		 get { } //Length: 4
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
	public GetAccountFeatureFlagsResponse GetAccountFeatureFlagsResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetAccountSocialLinkDataResponse GetAccountSocialLinkDataResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetEndOfGameProgressionDependenciesResponse GetEndOfGameProgressionDependenciesResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetEndOfGameRateMatchDependenciesResponse GetEndOfGameRateMatchDependenciesResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetLastSessionResponse GetLastSessionResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetPlayerRatingResponse GetPlayerRatingResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetProgressionResponse GetProgressionResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LockProgressionResponse LockProgressionResponse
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
	public static MessageParser<DataClientConsumer> Parser
	{
		 get { } //Length: 83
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
	public SaveAccountFeatureFlagsResponse SaveAccountFeatureFlagsResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveAccountSurveysCompletedResponse SaveAccountSurveysCompletedResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveCosmeticLoadoutResponse SaveCosmeticLoadoutResponse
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
	public SaveProgressionResponse SaveProgressionResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SaveRatingResponse SaveRatingResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public StartSessionResponse StartSessionResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SteamIdBlockResponse SteamIdBlockResponse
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
	public UpdateAccountSocialLinkDataResponse UpdateAccountSocialLinkDataResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public UpdateLastGameConnectionInfoResponse UpdateLastGameConnInfoResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static DataClientConsumer() { }

	[DebuggerNonUserCode]
	public DataClientConsumer() { }

	[DebuggerNonUserCode]
	public DataClientConsumer(DataClientConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearDataClientMessages() { }

	[DebuggerNonUserCode]
	public override DataClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DataClientConsumer other) { }

	public CheckDataResponse get_CheckDataResponse() { }

	public ClearLastGameConnectionInfoResponse get_ClearLastGameConnInfoResponse() { }

	public DataClientMessagesOneofCase get_DataClientMessagesCase() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public GetAccountFeatureFlagsResponse get_GetAccountFeatureFlagsResponse() { }

	public GetAccountSocialLinkDataResponse get_GetAccountSocialLinkDataResponse() { }

	public GetEndOfGameProgressionDependenciesResponse get_GetEndOfGameProgressionDependenciesResponse() { }

	public GetEndOfGameRateMatchDependenciesResponse get_GetEndOfGameRateMatchDependenciesResponse() { }

	public GetLastSessionResponse get_GetLastSessionResponse() { }

	public GetPlayerRatingResponse get_GetPlayerRatingResponse() { }

	public GetProgressionResponse get_GetProgressionResponse() { }

	public LockProgressionResponse get_LockProgressionResponse() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<DataClientConsumer> get_Parser() { }

	public ProfileResponse get_ProfileResponse() { }

	public SaveAccountFeatureFlagsResponse get_SaveAccountFeatureFlagsResponse() { }

	public SaveAccountSurveysCompletedResponse get_SaveAccountSurveysCompletedResponse() { }

	public SaveCosmeticLoadoutResponse get_SaveCosmeticLoadoutResponse() { }

	public SaveDeckResponse get_SaveDeckResponse() { }

	public SaveDecksResponse get_SaveDecksResponse() { }

	public SaveProgressionResponse get_SaveProgressionResponse() { }

	public SaveRatingResponse get_SaveRatingResponse() { }

	public StartSessionResponse get_StartSessionResponse() { }

	public SteamIdBlockResponse get_SteamIdBlockResponse() { }

	public SteamWipeAccountRequest get_SteamWipeAccountRequest() { }

	public UpdateAccountSocialLinkDataResponse get_UpdateAccountSocialLinkDataResponse() { }

	public UpdateLastGameConnectionInfoResponse get_UpdateLastGameConnInfoResponse() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DataClientConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CheckDataResponse(CheckDataResponse value) { }

	public void set_ClearLastGameConnInfoResponse(ClearLastGameConnectionInfoResponse value) { }

	public void set_Error(Error value) { }

	public void set_GetAccountFeatureFlagsResponse(GetAccountFeatureFlagsResponse value) { }

	public void set_GetAccountSocialLinkDataResponse(GetAccountSocialLinkDataResponse value) { }

	public void set_GetEndOfGameProgressionDependenciesResponse(GetEndOfGameProgressionDependenciesResponse value) { }

	public void set_GetEndOfGameRateMatchDependenciesResponse(GetEndOfGameRateMatchDependenciesResponse value) { }

	public void set_GetLastSessionResponse(GetLastSessionResponse value) { }

	public void set_GetPlayerRatingResponse(GetPlayerRatingResponse value) { }

	public void set_GetProgressionResponse(GetProgressionResponse value) { }

	public void set_LockProgressionResponse(LockProgressionResponse value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProfileResponse(ProfileResponse value) { }

	public void set_SaveAccountFeatureFlagsResponse(SaveAccountFeatureFlagsResponse value) { }

	public void set_SaveAccountSurveysCompletedResponse(SaveAccountSurveysCompletedResponse value) { }

	public void set_SaveCosmeticLoadoutResponse(SaveCosmeticLoadoutResponse value) { }

	public void set_SaveDeckResponse(SaveDeckResponse value) { }

	public void set_SaveDecksResponse(SaveDecksResponse value) { }

	public void set_SaveProgressionResponse(SaveProgressionResponse value) { }

	public void set_SaveRatingResponse(SaveRatingResponse value) { }

	public void set_StartSessionResponse(StartSessionResponse value) { }

	public void set_SteamIdBlockResponse(SteamIdBlockResponse value) { }

	public void set_SteamWipeAccountRequest(SteamWipeAccountRequest value) { }

	public void set_UpdateAccountSocialLinkDataResponse(UpdateAccountSocialLinkDataResponse value) { }

	public void set_UpdateLastGameConnInfoResponse(UpdateLastGameConnectionInfoResponse value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

