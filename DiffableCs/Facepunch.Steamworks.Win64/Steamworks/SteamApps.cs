namespace Steamworks;

public class SteamApps : SteamSharedClass<SteamApps>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<DlcInstalled_t> <>9__3_0; //Field offset: 0x8
		public static Action<NewUrlLaunchParameters_t> <>9__3_1; //Field offset: 0x10
		public static Func<Byte, String> <>9__44_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal string <GetFileDetailsAsync>b__44_0(byte x) { }

		internal void <InstallEvents>b__3_0(DlcInstalled_t x) { }

		internal void <InstallEvents>b__3_1(NewUrlLaunchParameters_t x) { }

	}

	[CompilerGenerated]
	private sealed class <DlcInformation>d__29 : IEnumerable<DlcInformation>, IEnumerable, IEnumerator<DlcInformation>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private DlcInformation <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x30
		private AppId <appid>5__2; //Field offset: 0x34
		private bool <available>5__3; //Field offset: 0x38
		private int <i>5__4; //Field offset: 0x3C

		private override DlcInformation System.Collections.Generic.IEnumerator<Steamworks.Data.DlcInformation>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 21
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 85
		}

		[DebuggerHidden]
		public <DlcInformation>d__29(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<DlcInformation> System.Collections.Generic.IEnumerable<Steamworks.Data.DlcInformation>.GetEnumerator() { }

		[DebuggerHidden]
		private override DlcInformation System.Collections.Generic.IEnumerator<Steamworks.Data.DlcInformation>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <GetFileDetailsAsync>d__44 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<FileDetails>> <>t__builder; //Field offset: 0x8
		public string filename; //Field offset: 0x20
		private CallResult<FileDetailsResult_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <InstalledDepots>d__35 : IEnumerable<DepotId>, IEnumerable, IEnumerator<DepotId>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private DepotId <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private AppId appid; //Field offset: 0x1C
		public AppId <>3__appid; //Field offset: 0x20
		private DepotId_t[] <depots>5__2; //Field offset: 0x28
		private uint <count>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x34

		private override DepotId System.Collections.Generic.IEnumerator<Steamworks.Data.DepotId>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 72
		}

		[DebuggerHidden]
		public <InstalledDepots>d__35(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<DepotId> System.Collections.Generic.IEnumerable<Steamworks.Data.DepotId>.GetEnumerator() { }

		[DebuggerHidden]
		private override DepotId System.Collections.Generic.IEnumerator<Steamworks.Data.DepotId>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private static Action<AppId> OnDlcInstalled; //Field offset: 0x0
	[CompilerGenerated]
	private static Action OnNewLaunchParameters; //Field offset: 0x8

	public static event Action<AppId> OnDlcInstalled
	{
		[CompilerGenerated]
		 add { } //Length: 391
		[CompilerGenerated]
		 remove { } //Length: 391
	}

	public static event Action OnNewLaunchParameters
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public static SteamId AppOwner
	{
		 get { } //Length: 145
	}

	public static String[] AvailableLanguages
	{
		 get { } //Length: 416
	}

	public static int BuildId
	{
		 get { } //Length: 145
	}

	public static string CommandLine
	{
		 get { } //Length: 56
	}

	public static string CurrentBetaName
	{
		 get { } //Length: 63
	}

	public static string GameLanguage
	{
		 get { } //Length: 158
	}

	internal static ISteamApps Internal
	{
		internal get { } //Length: 149
	}

	public static bool IsCybercafe
	{
		 get { } //Length: 154
	}

	public static bool IsLowViolence
	{
		 get { } //Length: 154
	}

	public static bool IsSubscribed
	{
		 get { } //Length: 154
	}

	public static bool IsSubscribedFromFamilySharing
	{
		 get { } //Length: 154
	}

	public static bool IsSubscribedFromFreeWeekend
	{
		 get { } //Length: 154
	}

	public static bool IsVACBanned
	{
		 get { } //Length: 154
	}

	public SteamApps() { }

	[CompilerGenerated]
	public static void add_OnDlcInstalled(Action<AppId> value) { }

	[CompilerGenerated]
	public static void add_OnNewLaunchParameters(Action value) { }

	public static string AppInstallDir(AppId appid = null) { }

	public static DownloadProgress DlcDownloadProgress(AppId appid) { }

	[IteratorStateMachine(typeof(<DlcInformation>d__29))]
	public static IEnumerable<DlcInformation> DlcInformation() { }

	public static SteamId get_AppOwner() { }

	public static String[] get_AvailableLanguages() { }

	public static int get_BuildId() { }

	public static string get_CommandLine() { }

	public static string get_CurrentBetaName() { }

	public static string get_GameLanguage() { }

	internal static ISteamApps get_Internal() { }

	public static bool get_IsCybercafe() { }

	public static bool get_IsLowViolence() { }

	public static bool get_IsSubscribed() { }

	public static bool get_IsSubscribedFromFamilySharing() { }

	public static bool get_IsSubscribedFromFreeWeekend() { }

	public static bool get_IsVACBanned() { }

	[AsyncStateMachine(typeof(<GetFileDetailsAsync>d__44))]
	public static Task<Nullable`1<FileDetails>> GetFileDetailsAsync(string filename) { }

	public static string GetLaunchParam(string param) { }

	internal virtual bool InitializeInterface(bool server) { }

	public static void InstallDlc(AppId appid) { }

	[IteratorStateMachine(typeof(<InstalledDepots>d__35))]
	public static IEnumerable<DepotId> InstalledDepots(AppId appid = null) { }

	internal static void InstallEvents() { }

	public static bool IsAppInstalled(AppId appid) { }

	public static bool IsDlcInstalled(AppId appid) { }

	public static bool IsSubscribedToApp(AppId appid) { }

	public static bool IsTimedTrial(out int secondsAllowed, out int secondsPlayed) { }

	public static void MarkContentCorrupt(bool missingFilesOnly) { }

	public static DateTime PurchaseTime(AppId appid = null) { }

	[CompilerGenerated]
	public static void remove_OnDlcInstalled(Action<AppId> value) { }

	[CompilerGenerated]
	public static void remove_OnNewLaunchParameters(Action value) { }

	public static void UninstallDlc(AppId appid) { }

}

