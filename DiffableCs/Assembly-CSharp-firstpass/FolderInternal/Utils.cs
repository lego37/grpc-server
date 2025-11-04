namespace FolderInternal;

public static class Utils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public string path; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <GetFolderWithPath>b__0(FolderInfo f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public string guid; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <GetFolderWithGUID>b__0(FolderInfo f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public string filepath; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal bool <RemoveFolderWithPath>b__0(FolderInfo f) { }

	}

	private const string dataFilename = "folder_changes.txt"; //Field offset: 0x0
	private static List<FolderInfo> _folders; //Field offset: 0x0

	private static string dataFilepath
	{
		private get { } //Length: 208
	}

	private static List<FolderInfo> folders
	{
		private get { } //Length: 183
	}

	private static void CreateFoldersFileIfNotExists() { }

	public static bool FolderWithGUIDExists(string guid) { }

	public static bool FolderWithPathExists(string path) { }

	private static string get_dataFilepath() { }

	private static List<FolderInfo> get_folders() { }

	private static List<FolderInfo> GetFolders() { }

	public static FolderInfo GetFolderWithGUID(string guid) { }

	public static FolderInfo GetFolderWithPath(string path) { }

	public static string GetGUIDFromPath(string path, bool showError = true) { }

	public static void RegisterNewFolder(string filepath, string guid) { }

	public static void RemoveFolderWithPath(string filepath) { }

	private static void SaveFolders() { }

	public static void UpdateFolderPath(string guid, string filepath) { }

}

