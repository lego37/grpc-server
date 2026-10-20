namespace Steamworks.Ugc;

public struct Query
{
	[CompilerGenerated]
	private struct <GetPageAsync>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<ResultPage>> <>t__builder; //Field offset: 0x8
		public int page; //Field offset: 0x20
		public Query <>4__this; //Field offset: 0x28
		private CallResult<SteamUGCQueryCompleted_t> <>u__1; //Field offset: 0xB8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private UgcType matchingType; //Field offset: 0x0
	private UGCQuery queryType; //Field offset: 0x4
	private AppId consumerApp; //Field offset: 0x8
	private AppId creatorApp; //Field offset: 0xC
	private string searchText; //Field offset: 0x10
	private Nullable<SteamId> steamid; //Field offset: 0x18
	private UserUGCList userType; //Field offset: 0x28
	private UserUGCListSortOrder userSort; //Field offset: 0x2C
	private PublishedFileId[] Files; //Field offset: 0x30
	private Nullable<Int32> maxCacheAge; //Field offset: 0x38
	private string language; //Field offset: 0x40
	private Nullable<Int32> trendDays; //Field offset: 0x48
	private List<String> requiredTags; //Field offset: 0x50
	private Nullable<Boolean> matchAnyTag; //Field offset: 0x58
	private List<String> excludedTags; //Field offset: 0x60
	private Dictionary<String, String> requiredKv; //Field offset: 0x68
	private Nullable<Boolean> WantsReturnOnlyIDs; //Field offset: 0x70
	private Nullable<Boolean> WantsReturnKeyValueTags; //Field offset: 0x72
	private Nullable<Boolean> WantsReturnLongDescription; //Field offset: 0x74
	private Nullable<Boolean> WantsReturnMetadata; //Field offset: 0x76
	private Nullable<Boolean> WantsReturnChildren; //Field offset: 0x78
	private Nullable<Boolean> WantsReturnAdditionalPreviews; //Field offset: 0x7A
	private Nullable<Boolean> WantsReturnTotalOnly; //Field offset: 0x7C
	private Nullable<UInt32> WantsReturnPlaytimeStats; //Field offset: 0x80
	private Nullable<Boolean> WantsDefaultStats; //Field offset: 0x88

	public static Query All
	{
		 get { } //Length: 60
	}

	public static Query AllGuides
	{
		 get { } //Length: 60
	}

	public static Query Artwork
	{
		 get { } //Length: 60
	}

	public static Query Collections
	{
		 get { } //Length: 60
	}

	public static Query ControllerBindings
	{
		 get { } //Length: 60
	}

	public static Query GameManagedItems
	{
		 get { } //Length: 60
	}

	public static Query IntegratedGuides
	{
		 get { } //Length: 60
	}

	public static Query Items
	{
		 get { } //Length: 56
	}

	public static Query ItemsMtx
	{
		 get { } //Length: 60
	}

	public static Query ItemsReadyToUse
	{
		 get { } //Length: 60
	}

	public static Query Screenshots
	{
		 get { } //Length: 60
	}

	public static Query UsableInGame
	{
		 get { } //Length: 60
	}

	public static Query Videos
	{
		 get { } //Length: 60
	}

	public static Query WebGuides
	{
		 get { } //Length: 60
	}

	public Query(UgcType type) { }

	public Query AddRequiredKeyValueTag(string key, string value) { }

	public Query AllowCachedResponse(int maxSecondsAge) { }

	private void ApplyConstraints(UGCQueryHandle_t handle) { }

	private void ApplyReturns(UGCQueryHandle_t handle) { }

	public Query CreatedByFollowedUsers() { }

	public Query CreatedByFriends() { }

	public Query FavoritedByFriends() { }

	public static Query get_All() { }

	public static Query get_AllGuides() { }

	public static Query get_Artwork() { }

	public static Query get_Collections() { }

	public static Query get_ControllerBindings() { }

	public static Query get_GameManagedItems() { }

	public static Query get_IntegratedGuides() { }

	public static Query get_Items() { }

	public static Query get_ItemsMtx() { }

	public static Query get_ItemsReadyToUse() { }

	public static Query get_Screenshots() { }

	public static Query get_UsableInGame() { }

	public static Query get_Videos() { }

	public static Query get_WebGuides() { }

	[AsyncStateMachine(typeof(<GetPageAsync>d__76))]
	public Task<Nullable`1<ResultPage>> GetPageAsync(int page) { }

	public Query InLanguage(string lang) { }

	internal Query LimitUser(SteamId steamid) { }

	public Query MatchAllTags() { }

	public Query MatchAnyTag() { }

	public Query NotYetRated() { }

	public Query RankedByAcceptanceDate() { }

	public Query RankedByAveragePlaytimeTrend() { }

	public Query RankedByLifetimeAveragePlaytime() { }

	public Query RankedByLifetimePlaytimeSessions() { }

	public Query RankedByNumTimesReported() { }

	public Query RankedByPlaytimeSessionsTrend() { }

	public Query RankedByPlaytimeTrend() { }

	public Query RankedByPublicationDate() { }

	public Query RankedByTextSearch() { }

	public Query RankedByTotalPlaytime() { }

	public Query RankedByTotalUniqueSubscriptions() { }

	public Query RankedByTotalVotesAsc() { }

	public Query RankedByTrend() { }

	public Query RankedByVote() { }

	public Query RankedByVotesUp() { }

	public Query SortByCreationDate() { }

	public Query SortByCreationDateAsc() { }

	public Query SortByModeration() { }

	public Query SortBySubscriptionDate() { }

	public Query SortByTitleAsc() { }

	public Query SortByUpdateDate() { }

	public Query SortByVoteScore() { }

	public Query WhereSearchText(string searchText) { }

	public Query WhereUserFavorited(SteamId user = null) { }

	public Query WhereUserFollowed(SteamId user = null) { }

	public Query WhereUserPublished(SteamId user = null) { }

	public Query WhereUserSubscribed(SteamId user = null) { }

	public Query WhereUserUsedOrPlayed(SteamId user = null) { }

	public Query WhereUserVotedDown(SteamId user = null) { }

	public Query WhereUserVotedOn(SteamId user = null) { }

	public Query WhereUserVotedUp(SteamId user = null) { }

	public Query WhereUserWillVoteLater(SteamId user = null) { }

	public Query WithAdditionalPreviews(bool b) { }

	public Query WithChildren(bool b) { }

	public Query WithDefaultStats(bool b) { }

	public Query WithFileId(PublishedFileId[] files) { }

	[Obsolete("Renamed to WithKeyValueTags")]
	public Query WithKeyValueTag(bool b) { }

	public Query WithKeyValueTags(bool b) { }

	public Query WithLongDescription(bool b) { }

	public Query WithMetadata(bool b) { }

	public Query WithOnlyIDs(bool b) { }

	public Query WithoutTag(string tag) { }

	public Query WithPlaytimeStats(uint unDays) { }

	public Query WithTag(string tag) { }

	public Query WithTotalOnly(bool b) { }

	public Query WithTrendDays(int days) { }

	public Query WithType(UgcType type) { }

}

