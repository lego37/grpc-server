namespace Steamworks;

public class SteamParties : SteamClientClass<SteamParties>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<AvailableBeaconLocationsUpdated_t> <>9__3_0; //Field offset: 0x8
		public static Action<ActiveBeaconsUpdated_t> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__3_0(AvailableBeaconLocationsUpdated_t x) { }

		internal void <InstallEvents>b__3_1(ActiveBeaconsUpdated_t x) { }

	}

	[CompilerGenerated]
	private sealed class <get_ActiveBeacons>d__13 : IEnumerable<PartyBeacon>, IEnumerable, IEnumerator<PartyBeacon>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private PartyBeacon <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private uint <i>5__2; //Field offset: 0x24

		private override PartyBeacon System.Collections.Generic.IEnumerator<Steamworks.PartyBeacon>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 74
		}

		[DebuggerHidden]
		public <get_ActiveBeacons>d__13(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<PartyBeacon> System.Collections.Generic.IEnumerable<Steamworks.PartyBeacon>.GetEnumerator() { }

		[DebuggerHidden]
		private override PartyBeacon System.Collections.Generic.IEnumerator<Steamworks.PartyBeacon>.get_Current() { }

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
	private static Action OnBeaconLocationsUpdated; //Field offset: 0x0
	[CompilerGenerated]
	private static Action OnActiveBeaconsUpdated; //Field offset: 0x8

	public static event Action OnActiveBeaconsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public static event Action OnBeaconLocationsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public static int ActiveBeaconCount
	{
		 get { } //Length: 145
	}

	public static IEnumerable<PartyBeacon> ActiveBeacons
	{
		[IteratorStateMachine(typeof(<get_ActiveBeacons>d__13))]
		 get { } //Length: 80
	}

	internal static ISteamParties Internal
	{
		internal get { } //Length: 153
	}

	public SteamParties() { }

	[CompilerGenerated]
	public static void add_OnActiveBeaconsUpdated(Action value) { }

	[CompilerGenerated]
	public static void add_OnBeaconLocationsUpdated(Action value) { }

	public static int get_ActiveBeaconCount() { }

	[IteratorStateMachine(typeof(<get_ActiveBeacons>d__13))]
	public static IEnumerable<PartyBeacon> get_ActiveBeacons() { }

	internal static ISteamParties get_Internal() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal void InstallEvents(bool server) { }

	[CompilerGenerated]
	public static void remove_OnActiveBeaconsUpdated(Action value) { }

	[CompilerGenerated]
	public static void remove_OnBeaconLocationsUpdated(Action value) { }

}

