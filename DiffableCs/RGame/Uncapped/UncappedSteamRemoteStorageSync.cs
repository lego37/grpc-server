namespace Uncapped;

public static class UncappedSteamRemoteStorageSync
{
	internal interface ISteamRemoteFile
	{

		public event Action Changed
		{
			[CompilerGenerated]
			 add { } //Length: 0
			[CompilerGenerated]
			 remove { } //Length: 0
		}

		public event Action WrittenToSteam
		{
			[CompilerGenerated]
			 add { } //Length: 0
			[CompilerGenerated]
			 remove { } //Length: 0
		}

		public string DebugName
		{
			 get { } //Length: 0
		}

		public string Id
		{
			 get { } //Length: 0
		}

		[CompilerGenerated]
		public void add_Changed(Action value) { }

		[CompilerGenerated]
		public void add_WrittenToSteam(Action value) { }

		public string get_DebugName() { }

		public string get_Id() { }

		public void Initialize() { }

		public bool Read(bool onlyAcceptIfNewer = true) { }

		public bool ReadJsonText(out string jsonText) { }

		[CompilerGenerated]
		public void remove_Changed(Action value) { }

		[CompilerGenerated]
		public void remove_WrittenToSteam(Action value) { }

		public void Reset() { }

		public bool Write(bool onlyWriteIfDirty = true) { }

	}

	internal interface ISteamRemoteFileDataAccessor
	{

		public event Action DataChanged
		{
			[CompilerGenerated]
			 add { } //Length: 0
			[CompilerGenerated]
			 remove { } //Length: 0
		}

		[CompilerGenerated]
		public void add_DataChanged(Action value) { }

		public object BuildSerializedData() { }

		[CompilerGenerated]
		public void remove_DataChanged(Action value) { }

		public void Reset() { }

		public void SetFromSerializedData(object data) { }

		public void Setup() { }

	}

	internal class SteamRemoteFile : ISteamRemoteFile
	{
		private class FileStorage
		{
			public string Id; //Field offset: 0x0
			public long LastEditDateTime; //Field offset: 0x0
			public TSerializedData Data; //Field offset: 0x0

			public FileStorage() { }

			public DateTime CalculateLocalLastEditDateTime() { }

		}

		private TFileAccess _dataAccess; //Field offset: 0x0
		[CompilerGenerated]
		private Action Changed; //Field offset: 0x0
		[CompilerGenerated]
		private Action WrittenToSteam; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string <Id>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string <DebugName>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private DateTime <LastEdit>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private bool <HasChanges>k__BackingField; //Field offset: 0x0

		public override event Action Changed
		{
			[CompilerGenerated]
			 add { } //Length: 235
			[CompilerGenerated]
			 remove { } //Length: 235
		}

		public override event Action WrittenToSteam
		{
			[CompilerGenerated]
			 add { } //Length: 235
			[CompilerGenerated]
			 remove { } //Length: 235
		}

		public TFileAccess DataAccess
		{
			 get { } //Length: 5
		}

		private string DebugHeaderText
		{
			private get { } //Length: 90
		}

		public override string DebugName
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public private bool HasChanges
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public override string Id
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public private DateTime LastEdit
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public SteamRemoteFile`2(string fileId, string debugName) { }

		[CompilerGenerated]
		public override void add_Changed(Action value) { }

		[CompilerGenerated]
		public override void add_WrittenToSteam(Action value) { }

		private FileStorage<TFileAccess, TSerializedData> BuildFileStorage() { }

		private string EstablishBackupPath() { }

		public TFileAccess get_DataAccess() { }

		private string get_DebugHeaderText() { }

		[CompilerGenerated]
		public override string get_DebugName() { }

		[CompilerGenerated]
		public bool get_HasChanges() { }

		[CompilerGenerated]
		public override string get_Id() { }

		[CompilerGenerated]
		public DateTime get_LastEdit() { }

		public override void Initialize() { }

		public void MarkAsChanged() { }

		public override bool Read(bool onlyAcceptIfNewer = true) { }

		public override bool ReadJsonText(out string jsonText) { }

		[CompilerGenerated]
		public override void remove_Changed(Action value) { }

		[CompilerGenerated]
		public override void remove_WrittenToSteam(Action value) { }

		public override void Reset() { }

		[CompilerGenerated]
		private void set_HasChanges(bool value) { }

		[CompilerGenerated]
		private void set_LastEdit(DateTime value) { }

		private bool SetFromFileStorage(FileStorage<TFileAccess, TSerializedData> file) { }

		public override bool Write(bool onlyWriteIfDirty = true) { }

	}

	public const uint ProductionMaxStorageFileCount = 10; //Field offset: 0x0
	public const ulong ProductionMaxStorageQuota = 1000000; //Field offset: 0x0
	public static SteamRemoteStorageError InitializationError; //Field offset: 0x0
	private const uint BytesErrorBuffer = 500; //Field offset: 0x0
	private static readonly string BackupRemoteSyncRoot; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly SteamRemoteFile<TailoredUXTracking, SerializedData> <TailoredUXTrackingFile>k__BackingField; //Field offset: 0x10
	public static readonly ISteamRemoteFile[] AllRemoteFiles; //Field offset: 0x18
	public static bool ShowJsonInLogOutput; //Field offset: 0x20

	public static SteamRemoteFile<TailoredUXTracking, SerializedData> TailoredUXTrackingFile
	{
		[CompilerGenerated]
		 get { } //Length: 84
	}

	private static UncappedSteamRemoteStorageSync() { }

	private static ulong CalculateBytesRemainingNoSteamGuard() { }

	public static bool EvaluateIsCloudEnabled() { }

	[CompilerGenerated]
	public static SteamRemoteFile<TailoredUXTracking, SerializedData> get_TailoredUXTrackingFile() { }

	public static void InitializeAll() { }

	public static void ResetAll() { }

	public static bool TryCalculateQuotaBytesRemaining(out ulong bytesRemaining) { }

	public static bool TryGetQuotaBytes(out ulong bytesUsed, out ulong quotaMaximum) { }

	public static SteamRemoteStorageError ValidateQuotaUsages() { }

}

