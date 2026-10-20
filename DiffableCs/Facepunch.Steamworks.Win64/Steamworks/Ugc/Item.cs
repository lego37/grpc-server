namespace Steamworks.Ugc;

public struct Item
{
	[CompilerGenerated]
	private struct <AddDependency>d__156 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		public PublishedFileId child; //Field offset: 0x158
		private CallResult<AddUGCDependencyResult_t> <>u__1; //Field offset: 0x160

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AddFavorite>d__81 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		private CallResult<UserFavoriteItemsListChanged_t> <>u__1; //Field offset: 0x158

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DownloadAsync>d__79 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		public Action<Single> progress; //Field offset: 0x158
		public int milisecondsUpdateDelay; //Field offset: 0x160
		public CancellationToken ct; //Field offset: 0x168
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x170

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetAsync>d__75 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Item>> <>t__builder; //Field offset: 0x8
		public PublishedFileId id; //Field offset: 0x20
		private TaskAwaiter<Nullable`1<ResultPage>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetUserVote>d__84 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<UserItemVote>> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		private CallResult<GetUserItemVoteResult_t> <>u__1; //Field offset: 0x158

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoveDependency>d__157 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		public PublishedFileId child; //Field offset: 0x158
		private CallResult<RemoveUGCDependencyResult_t> <>u__1; //Field offset: 0x160

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoveFavorite>d__82 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		private CallResult<UserFavoriteItemsListChanged_t> <>u__1; //Field offset: 0x158

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Subscribe>d__78 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		private CallResult<RemoteStorageSubscribePublishedFileResult_t> <>u__1; //Field offset: 0x158

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unsubscribe>d__80 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		private CallResult<RemoteStorageUnsubscribePublishedFileResult_t> <>u__1; //Field offset: 0x158

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Vote>d__83 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Result>> <>t__builder; //Field offset: 0x8
		public Item <>4__this; //Field offset: 0x20
		public bool up; //Field offset: 0x158
		private CallResult<SetUserItemVoteResult_t> <>u__1; //Field offset: 0x160

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal SteamUGCDetails_t details; //Field offset: 0x0
	internal PublishedFileId _id; //Field offset: 0x88
	[CompilerGenerated]
	private string <Title>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private String[] <Tags>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Dictionary<String, String> <KeyValueTags>k__BackingField; //Field offset: 0xA8
	public PublishedFileId[] Children; //Field offset: 0xB0
	[CompilerGenerated]
	private UgcAdditionalPreview[] <AdditionalPreviews>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private ulong <NumSubscriptions>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private ulong <NumFavorites>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private ulong <NumFollowers>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private ulong <NumUniqueSubscriptions>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private ulong <NumUniqueFavorites>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private ulong <NumUniqueFollowers>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private ulong <NumUniqueWebsiteViews>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private ulong <ReportScore>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private ulong <NumSecondsPlayed>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private ulong <NumPlaytimeSessions>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private ulong <NumComments>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private ulong <NumSecondsPlayedDuringTimePeriod>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private ulong <NumPlaytimeSessionsDuringTimePeriod>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private string <PreviewImageUrl>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private string <Metadata>k__BackingField; //Field offset: 0x130

	public internal UgcAdditionalPreview[] AdditionalPreviews
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public string ChangelogUrl
	{
		 get { } //Length: 168
	}

	public string CommentsUrl
	{
		 get { } //Length: 168
	}

	public AppId ConsumerApp
	{
		 get { } //Length: 4
	}

	public DateTime Created
	{
		 get { } //Length: 147
	}

	public AppId CreatorApp
	{
		 get { } //Length: 112
	}

	public internal string Description
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public string Directory
	{
		 get { } //Length: 108
	}

	public string DiscussUrl
	{
		 get { } //Length: 168
	}

	public float DownloadAmount
	{
		 get { } //Length: 400
	}

	public long DownloadBytesDownloaded
	{
		 get { } //Length: 242
	}

	public long DownloadBytesTotal
	{
		 get { } //Length: 242
	}

	public PublishedFileId Id
	{
		 get { } //Length: 8
	}

	public bool IsAcceptedForUse
	{
		 get { } //Length: 5
	}

	public bool IsBanned
	{
		 get { } //Length: 5
	}

	public bool IsDownloading
	{
		 get { } //Length: 21
	}

	public bool IsDownloadPending
	{
		 get { } //Length: 21
	}

	public bool IsFriendsOnly
	{
		 get { } //Length: 8
	}

	public bool IsInstalled
	{
		 get { } //Length: 21
	}

	public bool IsPrivate
	{
		 get { } //Length: 8
	}

	public bool IsPublic
	{
		 get { } //Length: 8
	}

	public bool IsSubscribed
	{
		 get { } //Length: 18
	}

	public internal Dictionary<String, String> KeyValueTags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public internal string Metadata
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public bool NeedsUpdate
	{
		 get { } //Length: 21
	}

	public internal ulong NumComments
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumFavorites
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumFollowers
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumPlaytimeSessions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumPlaytimeSessionsDuringTimePeriod
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumSecondsPlayed
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumSecondsPlayedDuringTimePeriod
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumSubscriptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumUniqueFavorites
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumUniqueFollowers
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumUniqueSubscriptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal ulong NumUniqueWebsiteViews
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public Friend Owner
	{
		 get { } //Length: 5
	}

	public internal string PreviewImageUrl
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public internal ulong ReportScore
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public Result Result
	{
		 get { } //Length: 4
	}

	public float Score
	{
		 get { } //Length: 9
	}

	public long SizeBytes
	{
		 get { } //Length: 143
	}

	private ItemState State
	{
		private get { } //Length: 165
	}

	public string StatsUrl
	{
		 get { } //Length: 168
	}

	public internal String[] Tags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public internal string Title
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public DateTime Updated
	{
		 get { } //Length: 147
	}

	public string Url
	{
		 get { } //Length: 168
	}

	public uint VotesDown
	{
		 get { } //Length: 4
	}

	public uint VotesUp
	{
		 get { } //Length: 4
	}

	public Item(PublishedFileId id) { }

	[AsyncStateMachine(typeof(<AddDependency>d__156))]
	public Task<Boolean> AddDependency(PublishedFileId child) { }

	[AsyncStateMachine(typeof(<AddFavorite>d__81))]
	public Task<Boolean> AddFavorite() { }

	public bool Download(bool highPriority = false) { }

	[AsyncStateMachine(typeof(<DownloadAsync>d__79))]
	public Task<Boolean> DownloadAsync(Action<Single> progress = null, int milisecondsUpdateDelay = 60, CancellationToken ct = null) { }

	public Editor Edit() { }

	internal static Item From(SteamUGCDetails_t details) { }

	[CompilerGenerated]
	[IsReadOnly]
	public UgcAdditionalPreview[] get_AdditionalPreviews() { }

	public string get_ChangelogUrl() { }

	public string get_CommentsUrl() { }

	public AppId get_ConsumerApp() { }

	public DateTime get_Created() { }

	public AppId get_CreatorApp() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Description() { }

	public string get_Directory() { }

	public string get_DiscussUrl() { }

	public float get_DownloadAmount() { }

	public long get_DownloadBytesDownloaded() { }

	public long get_DownloadBytesTotal() { }

	public PublishedFileId get_Id() { }

	public bool get_IsAcceptedForUse() { }

	public bool get_IsBanned() { }

	public bool get_IsDownloading() { }

	public bool get_IsDownloadPending() { }

	public bool get_IsFriendsOnly() { }

	public bool get_IsInstalled() { }

	public bool get_IsPrivate() { }

	public bool get_IsPublic() { }

	public bool get_IsSubscribed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Dictionary<String, String> get_KeyValueTags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Metadata() { }

	public bool get_NeedsUpdate() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumComments() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumFavorites() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumFollowers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumPlaytimeSessions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumPlaytimeSessionsDuringTimePeriod() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumSecondsPlayed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumSecondsPlayedDuringTimePeriod() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumSubscriptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumUniqueFavorites() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumUniqueFollowers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumUniqueSubscriptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_NumUniqueWebsiteViews() { }

	public Friend get_Owner() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_PreviewImageUrl() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_ReportScore() { }

	public Result get_Result() { }

	public float get_Score() { }

	public long get_SizeBytes() { }

	private ItemState get_State() { }

	public string get_StatsUrl() { }

	[CompilerGenerated]
	[IsReadOnly]
	public String[] get_Tags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Title() { }

	public DateTime get_Updated() { }

	public string get_Url() { }

	public uint get_VotesDown() { }

	public uint get_VotesUp() { }

	[AsyncStateMachine(typeof(<GetAsync>d__75))]
	public static Task<Nullable`1<Item>> GetAsync(PublishedFileId id, int maxageseconds = 1800) { }

	[AsyncStateMachine(typeof(<GetUserVote>d__84))]
	public Task<Nullable`1<UserItemVote>> GetUserVote() { }

	public bool HasTag(string find) { }

	[AsyncStateMachine(typeof(<RemoveDependency>d__157))]
	public Task<Boolean> RemoveDependency(PublishedFileId child) { }

	[AsyncStateMachine(typeof(<RemoveFavorite>d__82))]
	public Task<Boolean> RemoveFavorite() { }

	[CompilerGenerated]
	internal void set_AdditionalPreviews(UgcAdditionalPreview[] value) { }

	[CompilerGenerated]
	internal void set_Description(string value) { }

	[CompilerGenerated]
	internal void set_KeyValueTags(Dictionary<String, String> value) { }

	[CompilerGenerated]
	internal void set_Metadata(string value) { }

	[CompilerGenerated]
	internal void set_NumComments(ulong value) { }

	[CompilerGenerated]
	internal void set_NumFavorites(ulong value) { }

	[CompilerGenerated]
	internal void set_NumFollowers(ulong value) { }

	[CompilerGenerated]
	internal void set_NumPlaytimeSessions(ulong value) { }

	[CompilerGenerated]
	internal void set_NumPlaytimeSessionsDuringTimePeriod(ulong value) { }

	[CompilerGenerated]
	internal void set_NumSecondsPlayed(ulong value) { }

	[CompilerGenerated]
	internal void set_NumSecondsPlayedDuringTimePeriod(ulong value) { }

	[CompilerGenerated]
	internal void set_NumSubscriptions(ulong value) { }

	[CompilerGenerated]
	internal void set_NumUniqueFavorites(ulong value) { }

	[CompilerGenerated]
	internal void set_NumUniqueFollowers(ulong value) { }

	[CompilerGenerated]
	internal void set_NumUniqueSubscriptions(ulong value) { }

	[CompilerGenerated]
	internal void set_NumUniqueWebsiteViews(ulong value) { }

	[CompilerGenerated]
	internal void set_PreviewImageUrl(string value) { }

	[CompilerGenerated]
	internal void set_ReportScore(ulong value) { }

	[CompilerGenerated]
	internal void set_Tags(String[] value) { }

	[CompilerGenerated]
	internal void set_Title(string value) { }

	[AsyncStateMachine(typeof(<Subscribe>d__78))]
	public Task<Boolean> Subscribe() { }

	[AsyncStateMachine(typeof(<Unsubscribe>d__80))]
	public Task<Boolean> Unsubscribe() { }

	[AsyncStateMachine(typeof(<Vote>d__83))]
	public Task<Nullable`1<Result>> Vote(bool up) { }

}

