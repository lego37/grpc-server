namespace Steamworks;

internal class ISteamMusic : SteamInterface
{

	private static bool _BIsEnabled(IntPtr self) { }

	private static bool _BIsPlaying(IntPtr self) { }

	private static MusicStatus _GetPlaybackStatus(IntPtr self) { }

	private static float _GetVolume(IntPtr self) { }

	private static void _Pause(IntPtr self) { }

	private static void _Play(IntPtr self) { }

	private static void _PlayNext(IntPtr self) { }

	private static void _PlayPrevious(IntPtr self) { }

	private static void _SetVolume(IntPtr self, float flVolume) { }

	internal ISteamMusic(bool IsGameServer) { }

	internal bool BIsEnabled() { }

	internal bool BIsPlaying() { }

	internal MusicStatus GetPlaybackStatus() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal float GetVolume() { }

	internal void Pause() { }

	internal void Play() { }

	internal void PlayNext() { }

	internal void PlayPrevious() { }

	internal void SetVolume(float flVolume) { }

	internal static IntPtr SteamAPI_SteamMusic_v001() { }

}

