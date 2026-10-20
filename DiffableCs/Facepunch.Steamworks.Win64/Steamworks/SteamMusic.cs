namespace Steamworks;

public class SteamMusic : SteamClientClass<SteamMusic>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<PlaybackStatusHasChanged_t> <>9__3_0; //Field offset: 0x8
		public static Action<VolumeHasChanged_t> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__3_0(PlaybackStatusHasChanged_t x) { }

		internal void <InstallEvents>b__3_1(VolumeHasChanged_t x) { }

	}

	[CompilerGenerated]
	private static Action OnPlaybackChanged; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Single> OnVolumeChanged; //Field offset: 0x8

	public static event Action OnPlaybackChanged
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public static event Action<Single> OnVolumeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	internal static ISteamMusic Internal
	{
		internal get { } //Length: 153
	}

	public static bool IsEnabled
	{
		 get { } //Length: 154
	}

	public static bool IsPlaying
	{
		 get { } //Length: 154
	}

	public static MusicStatus Status
	{
		 get { } //Length: 145
	}

	public static float Volume
	{
		 get { } //Length: 145
		 set { } //Length: 165
	}

	public SteamMusic() { }

	[CompilerGenerated]
	public static void add_OnPlaybackChanged(Action value) { }

	[CompilerGenerated]
	public static void add_OnVolumeChanged(Action<Single> value) { }

	internal static ISteamMusic get_Internal() { }

	public static bool get_IsEnabled() { }

	public static bool get_IsPlaying() { }

	public static MusicStatus get_Status() { }

	public static float get_Volume() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents() { }

	public static void Pause() { }

	public static void Play() { }

	public static void PlayNext() { }

	public static void PlayPrevious() { }

	[CompilerGenerated]
	public static void remove_OnPlaybackChanged(Action value) { }

	[CompilerGenerated]
	public static void remove_OnVolumeChanged(Action<Single> value) { }

	public static void set_Volume(float value) { }

}

