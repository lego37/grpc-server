namespace Steamworks.Ugc;

public struct Editor
{
	[CompilerGenerated]
	private struct <SubmitAsync>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<PublishResult> <>t__builder; //Field offset: 0x8
		public IProgress<Single> progress; //Field offset: 0x20
		public Editor <>4__this; //Field offset: 0x28
		public Action<PublishResult> onItemCreated; //Field offset: 0x98
		private PublishResult <result>5__2; //Field offset: 0xA0
		private CallResult<CreateItemResult_t> <>u__1; //Field offset: 0xB8
		private UGCUpdateHandle_t <handle>5__3; //Field offset: 0xD0
		private CallResult<SubmitItemUpdateResult_t> <updating>5__4; //Field offset: 0xD8
		private TaskAwaiter <>u__2; //Field offset: 0xF0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private PublishedFileId fileId; //Field offset: 0x0
	private bool creatingNew; //Field offset: 0x8
	private WorkshopFileType creatingType; //Field offset: 0xC
	private AppId consumerAppId; //Field offset: 0x10
	private string Title; //Field offset: 0x18
	private string Description; //Field offset: 0x20
	private string MetaData; //Field offset: 0x28
	private string ChangeLog; //Field offset: 0x30
	private string Language; //Field offset: 0x38
	private string PreviewFile; //Field offset: 0x40
	private DirectoryInfo ContentFolder; //Field offset: 0x48
	private Nullable<RemoteStoragePublishedFileVisibility> Visibility; //Field offset: 0x50
	private List<String> Tags; //Field offset: 0x58
	private Dictionary<String, List`1<String>> KeyValueTags; //Field offset: 0x60
	private HashSet<String> KeyValueTagsToRemove; //Field offset: 0x68

	public static Editor NewCollection
	{
		 get { } //Length: 45
	}

	public static Editor NewCommunityFile
	{
		 get { } //Length: 38
	}

	public static Editor NewGameManagedFile
	{
		 get { } //Length: 45
	}

	public static Editor NewMicrotransactionFile
	{
		 get { } //Length: 45
	}

	internal Editor(WorkshopFileType filetype) { }

	public Editor(PublishedFileId fileId) { }

	public Editor AddKeyValueTag(string key, string value) { }

	public Editor ForAppId(AppId id) { }

	public static Editor get_NewCollection() { }

	public static Editor get_NewCommunityFile() { }

	public static Editor get_NewGameManagedFile() { }

	public static Editor get_NewMicrotransactionFile() { }

	public Editor InLanguage(string t) { }

	public Editor RemoveKeyValueTags(string key) { }

	[AsyncStateMachine(typeof(<SubmitAsync>d__40))]
	public Task<PublishResult> SubmitAsync(IProgress<Single> progress = null, Action<PublishResult> onItemCreated = null) { }

	public Editor WithChangeLog(string t) { }

	public Editor WithContent(DirectoryInfo t) { }

	public Editor WithContent(string folderName) { }

	public Editor WithDescription(string t) { }

	public Editor WithFriendsOnlyVisibility() { }

	public Editor WithMetaData(string t) { }

	public Editor WithPreviewFile(string t) { }

	public Editor WithPrivateVisibility() { }

	public Editor WithPublicVisibility() { }

	public Editor WithTag(string tag) { }

	public Editor WithTitle(string t) { }

}

