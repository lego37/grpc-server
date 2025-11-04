namespace BugsnagUnity;

internal class CacheManager : ICacheManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, DateTime> <>9__22_0; //Field offset: 0x8
		public static Func<String, DateTime> <>9__33_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal DateTime <GetCreationOrderedFiles>b__33_0(string file) { }

		internal DateTime <RemoveOldestFiles>b__22_0(string file) { }

	}

	private static Configuration _configuration; //Field offset: 0x0
	private const string SESSION_FILE_SUFFIX = ".session"; //Field offset: 0x0
	private const string EVENT_FILE_SUFFIX = ".event"; //Field offset: 0x0
	private const int MAX_CACHED_DAYS = 60; //Field offset: 0x0
	private static string _deviceIdFile; //Field offset: 0x8

	private static string _cacheDirectory
	{
		private get { } //Length: 157
	}

	private static string _eventsDirectory
	{
		private get { } //Length: 104
	}

	private static string _sessionsDirectory
	{
		private get { } //Length: 104
	}

	private static CacheManager() { }

	public CacheManager(Configuration configuration) { }

	private static void CheckForDirectoryCreation() { }

	private void CheckForMaxCachedPayloads(String[] payloads, int maxPayloads) { }

	private void DeleteFile(string path) { }

	private static string get__cacheDirectory() { }

	private static string get__eventsDirectory() { }

	private static string get__sessionsDirectory() { }

	public override string GetCachedDeviceId() { }

	public override string GetCachedEvent(string id) { }

	private String[] GetCachedEventFiles() { }

	public override List<String> GetCachedEventIds() { }

	public override string GetCachedSession(string id) { }

	private String[] GetCachedSessionFiles() { }

	public override List<String> GetCachedSessionIds() { }

	private String[] GetCreationOrderedFiles(String[] files) { }

	private String[] GetFilesBySuffix(string path, string suffix) { }

	private string GetJsonFromCachePath(string path) { }

	private List<String> GetPayloadIDsFromDirectory(String[] files) { }

	public override void RemoveCachedEvent(string id) { }

	public override void RemoveCachedSession(string id) { }

	private void RemoveExpiredPayloads() { }

	private void RemoveOldestFiles(String[] filePaths, int numToRemove) { }

	private void RemovePayloadWithID(String[] files, string id) { }

	public override void SaveDeviceIdToCache(string deviceId) { }

	public override void SaveEventToCache(string id, string json) { }

	public override void SaveSessionToCache(string id, string json) { }

	private void WriteFile(string path, string data) { }

	private void WritePayloadToDisk(string jsonData, string path) { }

}

