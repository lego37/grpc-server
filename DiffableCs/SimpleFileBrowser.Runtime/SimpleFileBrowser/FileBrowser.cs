namespace SimpleFileBrowser;

public class FileBrowser : MonoBehaviour, IListViewAdapter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<FileSystemEntry> <>9__222_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <RefreshFiles>b__222_0(FileSystemEntry entry1, FileSystemEntry entry2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass227_0
	{
		public FileSystemEntry fileInfo; //Field offset: 0x10
		public FileBrowser <>4__this; //Field offset: 0x30

		public <>c__DisplayClass227_0() { }

		internal void <RenameSelectedFile>b__0(string newName) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass244_0
	{
		public bool directoryExists; //Field offset: 0x10
		public string path; //Field offset: 0x18

		public <>c__DisplayClass244_0() { }

		internal void <CheckDirectoryExistsWithTimeout>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <CreateNewFolderCoroutine>d__226 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FileBrowser <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <CreateNewFolderCoroutine>d__226(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <WaitForLoadDialog>d__250 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PickMode pickMode; //Field offset: 0x20
		public bool allowMultiSelection; //Field offset: 0x24
		public string initialPath; //Field offset: 0x28
		public string initialFilename; //Field offset: 0x30
		public string title; //Field offset: 0x38
		public string loadButtonText; //Field offset: 0x40

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <WaitForLoadDialog>d__250(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <WaitForSaveDialog>d__249 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PickMode pickMode; //Field offset: 0x20
		public bool allowMultiSelection; //Field offset: 0x24
		public string initialPath; //Field offset: 0x28
		public string initialFilename; //Field offset: 0x30
		public string title; //Field offset: 0x38
		public string saveButtonText; //Field offset: 0x40

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <WaitForSaveDialog>d__249(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal sealed class FileSystemEntryFilter : MulticastDelegate
	{

		public FileSystemEntryFilter(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(FileSystemEntry entry, AsyncCallback callback, object object) { }

		public override bool EndInvoke(IAsyncResult result) { }

		public override bool Invoke(FileSystemEntry entry) { }

	}

	private struct FiletypeIcon
	{
		public string extension; //Field offset: 0x0
		public Sprite icon; //Field offset: 0x8

	}

	internal class Filter
	{
		public readonly string name; //Field offset: 0x10
		public readonly String[] extensions; //Field offset: 0x18
		public readonly HashSet<String> extensionsSet; //Field offset: 0x20
		public readonly string defaultExtension; //Field offset: 0x28
		public readonly bool allExtensionsHaveSingleSuffix; //Field offset: 0x30

		internal Filter(string name) { }

		public Filter(string name, string extension) { }

		public Filter(string name, String[] extensions) { }

		public bool MatchesExtension(string extension, bool extensionMayHaveMultipleSuffixes) { }

		public virtual string ToString() { }

	}

	internal sealed class OnCancel : MulticastDelegate
	{

		public OnCancel(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	internal sealed class OnSuccess : MulticastDelegate
	{

		public OnSuccess(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(String[] paths, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(String[] paths) { }

	}

	internal enum Permission
	{
		Denied = 0,
		Granted = 1,
		ShouldAsk = 2,
	}

	internal enum PickMode
	{
		Files = 0,
		Folders = 1,
		FilesAndFolders = 2,
	}

	private struct QuickLink
	{
		public SpecialFolder target; //Field offset: 0x0
		public string name; //Field offset: 0x8
		public Sprite icon; //Field offset: 0x10

	}

	private const int FILENAME_INPUT_FIELD_MAX_FILE_COUNT = 7; //Field offset: 0x0
	private const string SAF_PICK_FOLDER_QUICK_LINK_PATH = "SAF_PICK_FOLDER"; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <IsOpen>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <Success>k__BackingField; //Field offset: 0x1
	[CompilerGenerated]
	private static String[] <Result>k__BackingField; //Field offset: 0x8
	private static bool m_askPermissions; //Field offset: 0x10
	private static bool m_singleClickMode; //Field offset: 0x11
	private static FileSystemEntryFilter m_displayedEntriesFilter; //Field offset: 0x18
	private static float m_drivesRefreshInterval; //Field offset: 0x20
	private static bool m_displayHiddenFilesToggle; //Field offset: 0x24
	private static string m_allFilesFilterText; //Field offset: 0x28
	private static string m_foldersFilterText; //Field offset: 0x30
	private static string m_pickFolderQuickLinkText; //Field offset: 0x38
	private static FileBrowser m_instance; //Field offset: 0x40
	private static bool quickLinksInitialized; //Field offset: 0x48
	[SerializeField]
	private UISkin m_skin; //Field offset: 0x20
	private int m_skinVersion; //Field offset: 0x28
	private Sprite m_skinPrevDriveIcon; //Field offset: 0x30
	private Sprite m_skinPrevFolderIcon; //Field offset: 0x38
	[Header("Settings")]
	[SerializeField]
	internal int minWidth; //Field offset: 0x40
	[SerializeField]
	internal int minHeight; //Field offset: 0x44
	[SerializeField]
	private float narrowScreenWidth; //Field offset: 0x48
	[SerializeField]
	private float quickLinksMaxWidthPercentage; //Field offset: 0x4C
	[SerializeField]
	private bool sortFilesByName; //Field offset: 0x50
	[FormerlySerializedAs("excludeExtensions")]
	[SerializeField]
	private String[] excludedExtensions; //Field offset: 0x58
	[SerializeField]
	private QuickLink[] quickLinks; //Field offset: 0x60
	private readonly HashSet<String> excludedExtensionsSet; //Field offset: 0x68
	[SerializeField]
	private bool generateQuickLinksForDrives; //Field offset: 0x70
	[SerializeField]
	private bool contextMenuShowDeleteButton; //Field offset: 0x71
	[SerializeField]
	private bool contextMenuShowRenameButton; //Field offset: 0x72
	[SerializeField]
	private bool showResizeCursor; //Field offset: 0x73
	[Header("Internal References")]
	[SerializeField]
	private FileBrowserMovement window; //Field offset: 0x78
	private RectTransform windowTR; //Field offset: 0x80
	[SerializeField]
	private RectTransform topViewNarrowScreen; //Field offset: 0x88
	[SerializeField]
	private RectTransform middleView; //Field offset: 0x90
	private Vector2 middleViewOriginalPosition; //Field offset: 0x98
	private Vector2 middleViewOriginalSize; //Field offset: 0xA0
	[SerializeField]
	private RectTransform middleViewQuickLinks; //Field offset: 0xA8
	private Vector2 middleViewQuickLinksOriginalSize; //Field offset: 0xB0
	[SerializeField]
	private RectTransform middleViewFiles; //Field offset: 0xB8
	[SerializeField]
	private RectTransform middleViewSeparator; //Field offset: 0xC0
	[SerializeField]
	private FileBrowserItem itemPrefab; //Field offset: 0xC8
	private readonly List<FileBrowserItem> allItems; //Field offset: 0xD0
	[SerializeField]
	private FileBrowserQuickLink quickLinkPrefab; //Field offset: 0xD8
	private readonly List<FileBrowserQuickLink> allQuickLinks; //Field offset: 0xE0
	[SerializeField]
	private Text titleText; //Field offset: 0xE8
	[SerializeField]
	private Button backButton; //Field offset: 0xF0
	[SerializeField]
	private Button forwardButton; //Field offset: 0xF8
	[SerializeField]
	private Button upButton; //Field offset: 0x100
	[SerializeField]
	private Button moreOptionsButton; //Field offset: 0x108
	[SerializeField]
	private InputField pathInputField; //Field offset: 0x110
	[SerializeField]
	private RectTransform pathInputFieldSlotTop; //Field offset: 0x118
	[SerializeField]
	private RectTransform pathInputFieldSlotBottom; //Field offset: 0x120
	[SerializeField]
	private InputField searchInputField; //Field offset: 0x128
	[SerializeField]
	private RectTransform quickLinksContainer; //Field offset: 0x130
	[SerializeField]
	private ScrollRect quickLinksScrollRect; //Field offset: 0x138
	[SerializeField]
	private RectTransform filesContainer; //Field offset: 0x140
	[SerializeField]
	private ScrollRect filesScrollRect; //Field offset: 0x148
	[SerializeField]
	private RecycledListView listView; //Field offset: 0x150
	[SerializeField]
	private InputField filenameInputField; //Field offset: 0x158
	[SerializeField]
	private Text filenameInputFieldOverlayText; //Field offset: 0x160
	[SerializeField]
	private Image filenameImage; //Field offset: 0x168
	[SerializeField]
	private Dropdown filtersDropdown; //Field offset: 0x170
	[SerializeField]
	private RectTransform filtersDropdownContainer; //Field offset: 0x178
	[SerializeField]
	private Text filterItemTemplate; //Field offset: 0x180
	[SerializeField]
	private Toggle showHiddenFilesToggle; //Field offset: 0x188
	[SerializeField]
	private Text submitButtonText; //Field offset: 0x190
	[SerializeField]
	private Button[] allButtons; //Field offset: 0x198
	[SerializeField]
	private RectTransform moreOptionsContextMenuPosition; //Field offset: 0x1A0
	[SerializeField]
	private FileBrowserRenamedItem renameItem; //Field offset: 0x1A8
	[SerializeField]
	private FileBrowserContextMenu contextMenu; //Field offset: 0x1B0
	[SerializeField]
	private FileBrowserDeleteConfirmationPanel deleteConfirmationPanel; //Field offset: 0x1B8
	[SerializeField]
	private FileBrowserCursorHandler resizeCursorHandler; //Field offset: 0x1C0
	internal RectTransform rectTransform; //Field offset: 0x1C8
	private Canvas canvas; //Field offset: 0x1D0
	private FileAttributes ignoredFileAttributes; //Field offset: 0x1D8
	private FileSystemEntry[] allFileEntries; //Field offset: 0x1E0
	private readonly List<FileSystemEntry> validFileEntries; //Field offset: 0x1E8
	private readonly List<Int32> selectedFileEntries; //Field offset: 0x1F0
	private readonly List<String> pendingFileEntrySelection; //Field offset: 0x1F8
	private int multiSelectionPivotFileEntry; //Field offset: 0x200
	private StringBuilder multiSelectionFilenameBuilder; //Field offset: 0x208
	private readonly List<Filter> filters; //Field offset: 0x210
	private Filter allFilesFilter; //Field offset: 0x218
	private bool showAllFilesFilter; //Field offset: 0x220
	private bool allFiltersHaveSingleSuffix; //Field offset: 0x221
	private bool allExcludedExtensionsHaveSingleSuffix; //Field offset: 0x222
	private string defaultInitialPath; //Field offset: 0x228
	private int currentPathIndex; //Field offset: 0x230
	private readonly List<String> pathsFollowed; //Field offset: 0x238
	private HashSet<Char> invalidFilenameChars; //Field offset: 0x240
	private float drivesNextRefreshTime; //Field offset: 0x248
	private String[] driveQuickLinks; //Field offset: 0x250
	private int numberOfDriveQuickLinks; //Field offset: 0x258
	private readonly List<String> timedOutDirectoryExistsRequests; //Field offset: 0x260
	private bool canvasDimensionsChanged; //Field offset: 0x268
	private readonly CompareInfo textComparer; //Field offset: 0x270
	private readonly CompareOptions textCompareOptions; //Field offset: 0x278
	private PointerEventData nullPointerEventData; //Field offset: 0x280
	private string m_currentPath; //Field offset: 0x288
	private string m_searchString; //Field offset: 0x290
	private bool m_acceptNonExistingFilename; //Field offset: 0x298
	private PickMode m_pickerMode; //Field offset: 0x29C
	private bool m_allowMultiSelection; //Field offset: 0x2A0
	private bool m_multiSelectionToggleSelectionMode; //Field offset: 0x2A1
	private OnSuccess onSuccess; //Field offset: 0x2A8
	private OnCancel onCancel; //Field offset: 0x2B0

	public static event FileSystemEntryFilter DisplayedEntriesFilter
	{
		 add { } //Length: 859
		 remove { } //Length: 589
	}

	private bool AcceptNonExistingFilename
	{
		private get { } //Length: 8
		private set { } //Length: 7
	}

	private bool AllExtensionsHaveSingleSuffix
	{
		private get { } //Length: 84
	}

	public static string AllFilesFilterText
	{
		 get { } //Length: 84
		 set { } //Length: 1348
	}

	internal bool AllowMultiSelection
	{
		internal get { } //Length: 8
		private set { } //Length: 7
	}

	public static bool AskPermissions
	{
		 get { } //Length: 84
		 set { } //Length: 89
	}

	private string CurrentPath
	{
		private get { } //Length: 8
		private set { } //Length: 1444
	}

	public static bool DisplayHiddenFilesToggle
	{
		 get { } //Length: 84
		 set { } //Length: 607
	}

	public static float DrivesRefreshInterval
	{
		 get { } //Length: 85
		 set { } //Length: 98
	}

	public static string FoldersFilterText
	{
		 get { } //Length: 84
		 set { } //Length: 827
	}

	private static FileBrowser Instance
	{
		private get { } //Length: 902
	}

	public private static bool IsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 88
	}

	private string LastBrowsedFolder
	{
		private get { } //Length: 117
		private set { } //Length: 65
	}

	internal bool MultiSelectionToggleSelectionMode
	{
		internal get { } //Length: 8
		private set { } //Length: 512
	}

	internal PickMode PickerMode
	{
		internal get { } //Length: 7
		private set { } //Length: 1168
	}

	public static string PickFolderQuickLinkText
	{
		 get { } //Length: 84
		 set { } //Length: 995
	}

	public private static String[] Result
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		private set { } //Length: 183
	}

	private string SearchString
	{
		private get { } //Length: 8
		private set { } //Length: 225
	}

	public static bool ShowHiddenFiles
	{
		 get { } //Length: 99
		 set { } //Length: 111
	}

	private override int SimpleFileBrowser.IListViewAdapter.Count
	{
		private get { } //Length: 68
	}

	private override float SimpleFileBrowser.IListViewAdapter.ItemHeight
	{
		private get { } //Length: 31
	}

	private override OnItemClickedHandler SimpleFileBrowser.IListViewAdapter.OnItemClicked
	{
		private get { } //Length: 3
		private set { } //Length: 3
	}

	public static bool SingleClickMode
	{
		 get { } //Length: 84
		 set { } //Length: 89
	}

	public static UISkin Skin
	{
		 get { } //Length: 84
		 set { } //Length: 609
	}

	private string SubmitButtonText
	{
		private get { } //Length: 45
		private set { } //Length: 42
	}

	public private static bool Success
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		private set { } //Length: 89
	}

	private string Title
	{
		private get { } //Length: 45
		private set { } //Length: 42
	}

	private static FileBrowser() { }

	public FileBrowser() { }

	[CompilerGenerated]
	private void <CreateNewFolderCoroutine>b__226_0(string folderName) { }

	[CompilerGenerated]
	private void <DeleteSelectedFiles>b__228_0() { }

	public static void add_DisplayedEntriesFilter(FileSystemEntryFilter value) { }

	public static bool AddQuickLink(string name, string path, Sprite icon = null) { }

	private bool AddQuickLink(Sprite icon, string name, string path) { }

	private void Awake() { }

	private int CalculateLengthOfDropdownText(string str) { }

	private bool CheckDirectoryExistsWithTimeout(string path, int timeout = 750) { }

	public static Permission CheckPermission() { }

	public static void ClearQuickLinks() { }

	private void ClearQuickLinksInternal() { }

	public void CreateNewFolder() { }

	[IteratorStateMachine(typeof(<CreateNewFolderCoroutine>d__226))]
	private IEnumerator CreateNewFolderCoroutine() { }

	public void DeleteSelectedFiles() { }

	public void DeselectAllFiles() { }

	private void EnsureScrollViewIsWithinBounds() { }

	internal void EnsureWindowIsWithinBounds() { }

	private int ExtractFilenameFromInput(string input, ref int startIndex, out int nextStartIndex) { }

	private int FilenameInputToFileEntryIndex(string input, int startIndex, int length) { }

	private bool get_AcceptNonExistingFilename() { }

	private bool get_AllExtensionsHaveSingleSuffix() { }

	public static string get_AllFilesFilterText() { }

	internal bool get_AllowMultiSelection() { }

	public static bool get_AskPermissions() { }

	private string get_CurrentPath() { }

	public static bool get_DisplayHiddenFilesToggle() { }

	public static float get_DrivesRefreshInterval() { }

	public static string get_FoldersFilterText() { }

	private static FileBrowser get_Instance() { }

	[CompilerGenerated]
	public static bool get_IsOpen() { }

	private string get_LastBrowsedFolder() { }

	internal bool get_MultiSelectionToggleSelectionMode() { }

	internal PickMode get_PickerMode() { }

	public static string get_PickFolderQuickLinkText() { }

	[CompilerGenerated]
	public static String[] get_Result() { }

	private string get_SearchString() { }

	public static bool get_ShowHiddenFiles() { }

	public static bool get_SingleClickMode() { }

	public static UISkin get_Skin() { }

	private string get_SubmitButtonText() { }

	[CompilerGenerated]
	public static bool get_Success() { }

	private string get_Title() { }

	internal static string GetExtensionFromFilename(string filename, bool extractOnlyLastSuffix) { }

	internal Sprite GetIconForFileEntry(FileSystemEntry fileInfo) { }

	private string GetInitialPath(string initialPath) { }

	private string GetPathWithoutTrailingDirectorySeparator(string path) { }

	public void Hide() { }

	public static void HideDialog(bool invokeCancelCallback = false) { }

	private void InitializeQuickLinks() { }

	private void LateUpdate() { }

	private void OnApplicationFocus(bool focus) { }

	public void OnBackButtonPressed() { }

	public void OnCancelButtonClicked() { }

	internal void OnContextMenuTriggered(Vector2 pointerPos) { }

	private void OnFilenameInputChanged(string text) { }

	public void OnFilterChanged() { }

	public void OnForwardButtonPressed() { }

	public void OnItemHeld(FileBrowserItem item) { }

	public void OnItemSelected(FileBrowserItem item, bool isDoubleClick) { }

	public void OnMoreOptionsButtonClicked() { }

	private void OnOperationCanceled(bool invokeCancelCallback) { }

	private void OnOperationSuccessful(String[] paths) { }

	public void OnPathChanged(string newPath) { }

	private void OnRectTransformDimensionsChange() { }

	public void OnSearchStringChanged(string newSearchString) { }

	public void OnShowHiddenFilesToggleChanged() { }

	public void OnSubmitButtonClicked() { }

	public void OnUpButtonPressed() { }

	private char OnValidateFilenameInput(string text, int charIndex, char addedChar) { }

	internal void OnWindowDimensionsChanged(Vector2 size) { }

	private void PersistFileEntrySelection() { }

	private void RefreshDriveQuickLinks() { }

	public void RefreshFiles(bool pathChanged) { }

	private void RefreshSkin() { }

	public static void remove_DisplayedEntriesFilter(FileSystemEntryFilter value) { }

	public void RenameSelectedFile() { }

	public static Permission RequestPermission() { }

	public void SelectAllFiles() { }

	private void set_AcceptNonExistingFilename(bool value) { }

	public static void set_AllFilesFilterText(string value) { }

	private void set_AllowMultiSelection(bool value) { }

	public static void set_AskPermissions(bool value) { }

	private void set_CurrentPath(string value) { }

	public static void set_DisplayHiddenFilesToggle(bool value) { }

	public static void set_DrivesRefreshInterval(float value) { }

	public static void set_FoldersFilterText(string value) { }

	[CompilerGenerated]
	private static void set_IsOpen(bool value) { }

	private void set_LastBrowsedFolder(string value) { }

	private void set_MultiSelectionToggleSelectionMode(bool value) { }

	private void set_PickerMode(PickMode value) { }

	public static void set_PickFolderQuickLinkText(string value) { }

	[CompilerGenerated]
	private static void set_Result(String[] value) { }

	private void set_SearchString(string value) { }

	public static void set_ShowHiddenFiles(bool value) { }

	public static void set_SingleClickMode(bool value) { }

	public static void set_Skin(UISkin value) { }

	private void set_SubmitButtonText(string value) { }

	[CompilerGenerated]
	private static void set_Success(bool value) { }

	private void set_Title(string value) { }

	public static bool SetDefaultFilter(string defaultFilter) { }

	public static void SetExcludedExtensions(String[] excludedExtensions) { }

	public static void SetFilters(bool showAllFilesFilter, IEnumerable<String> filters) { }

	public static void SetFilters(bool showAllFilesFilter, Filter[] filters) { }

	public static void SetFilters(bool showAllFilesFilter, IEnumerable<Filter> filters) { }

	public static void SetFilters(bool showAllFilesFilter, String[] filters) { }

	public static void SetFilters(bool showAllFilesFilter) { }

	private static void SetFiltersPostProcessing() { }

	private static void SetFiltersPreProcessing(bool showAllFilesFilter) { }

	public void Show(string initialPath, string initialFilename) { }

	private void ShowContextMenuAt(Vector2 position, bool isMoreOptionsMenu) { }

	private static bool ShowDialogInternal(OnSuccess onSuccess, OnCancel onCancel, PickMode pickMode, bool allowMultiSelection, bool acceptNonExistingFilename, string initialPath, string initialFilename, string title, string submitButtonText) { }

	public static bool ShowLoadDialog(OnSuccess onSuccess, OnCancel onCancel, PickMode pickMode, bool allowMultiSelection = false, string initialPath = null, string initialFilename = null, string title = "Load", string loadButtonText = "Select") { }

	public static bool ShowSaveDialog(OnSuccess onSuccess, OnCancel onCancel, PickMode pickMode, bool allowMultiSelection = false, string initialPath = null, string initialFilename = null, string title = "Save", string saveButtonText = "Save") { }

	private override ListItem SimpleFileBrowser.IListViewAdapter.CreateItem() { }

	private override int SimpleFileBrowser.IListViewAdapter.get_Count() { }

	private override float SimpleFileBrowser.IListViewAdapter.get_ItemHeight() { }

	private override OnItemClickedHandler SimpleFileBrowser.IListViewAdapter.get_OnItemClicked() { }

	private override void SimpleFileBrowser.IListViewAdapter.set_OnItemClicked(OnItemClickedHandler value) { }

	private override void SimpleFileBrowser.IListViewAdapter.SetItemContent(ListItem item) { }

	private void Update() { }

	private void UpdateFilenameInputFieldWithSelection() { }

	private bool VerifyFilenameInput(string input, int startIndex, int length) { }

	[IteratorStateMachine(typeof(<WaitForLoadDialog>d__250))]
	public static IEnumerator WaitForLoadDialog(PickMode pickMode, bool allowMultiSelection = false, string initialPath = null, string initialFilename = null, string title = "Load", string loadButtonText = "Select") { }

	[IteratorStateMachine(typeof(<WaitForSaveDialog>d__249))]
	public static IEnumerator WaitForSaveDialog(PickMode pickMode, bool allowMultiSelection = false, string initialPath = null, string initialFilename = null, string title = "Save", string saveButtonText = "Save") { }

}

