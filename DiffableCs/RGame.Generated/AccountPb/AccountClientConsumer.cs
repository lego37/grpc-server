namespace AccountPb;

public sealed class AccountClientConsumer : IMessage<AccountClientConsumer>, IMessage, IEquatable<AccountClientConsumer>, IDeepCloneable<AccountClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AccountClientConsumer <.cctor>b__122_0() { }

	}

	internal enum AccountClientMessagesOneofCase
	{
		None = 0,
		StartSessionResponse = 10,
		ProfileResponse = 11,
		SaveDecksResponse = 12,
		SaveDeckResponse = 14,
		GetPlayerRatingResponse = 15,
		SaveRatingResponse = 16,
		GetProgressionResponse = 17,
		SaveProgressionResponse = 18,
		SteamIdBlockResponse = 19,
		GetLastSessionResponse = 20,
		GetAccountFeatureFlagsResponse = 21,
		SaveAccountFeatureFlagsResponse = 22,
		GetEndOfGameRateMatchDependenciesResponse = 23,
		UpdateLastGameConnInfoResponse = 24,
		SaveCosmeticLoadoutResponse = 25,
		ClearLastGameConnInfoResponse = 26,
		LockProgressionResponse = 27,
		GetEndOfGameProgressionDependenciesResponse = 28,
		GetSocialLinkRewardsResponse = 29,
		DebugCommandResponse = 30,
		SaveAccountSurveysCompletedResponse = 31,
	}

	private static readonly MessageParser<AccountClientConsumer> _parser; //Field offset: 0x0
	public const int SaveAccountSurveysCompletedResponseFieldNumber = 31; //Field offset: 0x0
	public const int DebugCommandResponseFieldNumber = 30; //Field offset: 0x0
	public const int GetSocialLinkRewardsResponseFieldNumber = 29; //Field offset: 0x0
	public const int GetEndOfGameProgressionDependenciesResponseFieldNumber = 28; //Field offset: 0x0
	public const int LockProgressionResponseFieldNumber = 27; //Field offset: 0x0
	public const int ClearLastGameConnInfoResponseFieldNumber = 26; //Field offset: 0x0
	public const int SaveCosmeticLoadoutResponseFieldNumber = 25; //Field offset: 0x0
	public const int UpdateLastGameConnInfoResponseFieldNumber = 24; //Field offset: 0x0
	public const int GetEndOfGameRateMatchDependenciesResponseFieldNumber = 23; //Field offset: 0x0
	public const int SaveAccountFeatureFlagsResponseFieldNumber = 22; //Field offset: 0x0
	public const int GetAccountFeatureFlagsResponseFieldNumber = 21; //Field offset: 0x0
	public const int GetLastSessionResponseFieldNumber = 20; //Field offset: 0x0
	public const int SteamIdBlockResponseFieldNumber = 19; //Field offset: 0x0
	public const int GetProgressionResponseFieldNumber = 17; //Field offset: 0x0
	public const int SaveRatingResponseFieldNumber = 16; //Field offset: 0x0
	public const int GetPlayerRatingResponseFieldNumber = 15; //Field offset: 0x0
	public const int SaveDeckResponseFieldNumber = 14; //Field offset: 0x0
	public const int SaveDecksResponseFieldNumber = 12; //Field offset: 0x0
	public const int ProfileResponseFieldNumber = 11; //Field offset: 0x0
	public const int StartSessionResponseFieldNumber = 10; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int SaveProgressionResponseFieldNumber = 18; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object accountClientMessages_; //Field offset: 0x28
	private AccountClientMessagesOneofCase accountClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public AccountClientMessagesOneofCase AccountClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ClearLastGameConnectionInfoResponse ClearLastGameConnInfoResponse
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
	public GetAccountFeatureFlagsResponse GetAccountFeatureFlagsResponse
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
	public GetSocialLinkRewardsResponse GetSocialLinkRewardsResponse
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
	public static MessageParser<AccountClientConsumer> Parser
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
	public UpdateLastGameConnectionInfoResponse UpdateLastGameConnInfoResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static AccountClientConsumer() { }

	[DebuggerNonUserCode]
	public AccountClientConsumer(AccountClientConsumer other) { }

	[DebuggerNonUserCode]
	public AccountClientConsumer() { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearAccountClientMessages() { }

	[DebuggerNonUserCode]
	public override AccountClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AccountClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AccountClientMessagesOneofCase get_AccountClientMessagesCase() { }

	public ClearLastGameConnectionInfoResponse get_ClearLastGameConnInfoResponse() { }

	public DebugCommandResponse get_DebugCommandResponse() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public GetAccountFeatureFlagsResponse get_GetAccountFeatureFlagsResponse() { }

	public GetEndOfGameProgressionDependenciesResponse get_GetEndOfGameProgressionDependenciesResponse() { }

	public GetEndOfGameRateMatchDependenciesResponse get_GetEndOfGameRateMatchDependenciesResponse() { }

	public GetLastSessionResponse get_GetLastSessionResponse() { }

	public GetPlayerRatingResponse get_GetPlayerRatingResponse() { }

	public GetProgressionResponse get_GetProgressionResponse() { }

	public GetSocialLinkRewardsResponse get_GetSocialLinkRewardsResponse() { }

	public LockProgressionResponse get_LockProgressionResponse() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<AccountClientConsumer> get_Parser() { }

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

	public UpdateLastGameConnectionInfoResponse get_UpdateLastGameConnInfoResponse() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AccountClientConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ClearLastGameConnInfoResponse(ClearLastGameConnectionInfoResponse value) { }

	public void set_DebugCommandResponse(DebugCommandResponse value) { }

	public void set_Error(Error value) { }

	public void set_GetAccountFeatureFlagsResponse(GetAccountFeatureFlagsResponse value) { }

	public void set_GetEndOfGameProgressionDependenciesResponse(GetEndOfGameProgressionDependenciesResponse value) { }

	public void set_GetEndOfGameRateMatchDependenciesResponse(GetEndOfGameRateMatchDependenciesResponse value) { }

	public void set_GetLastSessionResponse(GetLastSessionResponse value) { }

	public void set_GetPlayerRatingResponse(GetPlayerRatingResponse value) { }

	public void set_GetProgressionResponse(GetProgressionResponse value) { }

	public void set_GetSocialLinkRewardsResponse(GetSocialLinkRewardsResponse value) { }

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

	public void set_UpdateLastGameConnInfoResponse(UpdateLastGameConnectionInfoResponse value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

