namespace Steamworks;

public class SteamRemoteStorage : SteamClientClass<SteamRemoteStorage>
{
	[CompilerGenerated]
	private sealed class <get_Files>d__27 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private int <_>5__2; //Field offset: 0x24
		private int <i>5__3; //Field offset: 0x28

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public <get_Files>d__27(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public static int FileCount
	{
		 get { } //Length: 145
	}

	public static IEnumerable<String> Files
	{
		[IteratorStateMachine(typeof(<get_Files>d__27))]
		 get { } //Length: 80
	}

	internal static ISteamRemoteStorage Internal
	{
		internal get { } //Length: 153
	}

	public static bool IsCloudEnabled
	{
		 get { } //Length: 31
	}

	public static bool IsCloudEnabledForAccount
	{
		 get { } //Length: 154
	}

	public static bool IsCloudEnabledForApp
	{
		 get { } //Length: 154
		 set { } //Length: 159
	}

	public static ulong QuotaBytes
	{
		 get { } //Length: 176
	}

	public static ulong QuotaRemainingBytes
	{
		 get { } //Length: 176
	}

	public static ulong QuotaUsedBytes
	{
		 get { } //Length: 181
	}

	public SteamRemoteStorage() { }

	public static bool FileDelete(string filename) { }

	public static bool FileExists(string filename) { }

	public static bool FileForget(string filename) { }

	public static bool FilePersisted(string filename) { }

	public static Byte[] FileRead(string filename) { }

	public static int FileSize(string filename) { }

	public static DateTime FileTime(string filename) { }

	public static bool FileWrite(string filename, Byte[] data) { }

	public static int get_FileCount() { }

	[IteratorStateMachine(typeof(<get_Files>d__27))]
	public static IEnumerable<String> get_Files() { }

	internal static ISteamRemoteStorage get_Internal() { }

	public static bool get_IsCloudEnabled() { }

	public static bool get_IsCloudEnabledForAccount() { }

	public static bool get_IsCloudEnabledForApp() { }

	public static ulong get_QuotaBytes() { }

	public static ulong get_QuotaRemainingBytes() { }

	public static ulong get_QuotaUsedBytes() { }

	internal virtual bool InitializeInterface(bool server) { }

	public static void set_IsCloudEnabledForApp(bool value) { }

}

