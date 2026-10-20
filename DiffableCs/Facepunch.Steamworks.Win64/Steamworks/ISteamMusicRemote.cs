namespace Steamworks;

internal class ISteamMusicRemote : SteamInterface
{

	private static bool _BActivationSuccess(IntPtr self, bool bValue) { }

	private static bool _BIsCurrentMusicRemote(IntPtr self) { }

	private static bool _CurrentEntryDidChange(IntPtr self) { }

	private static bool _CurrentEntryIsAvailable(IntPtr self, bool bAvailable) { }

	private static bool _CurrentEntryWillChange(IntPtr self) { }

	private static bool _DeregisterSteamMusicRemote(IntPtr self) { }

	private static bool _EnableLooped(IntPtr self, bool bValue) { }

	private static bool _EnablePlaylists(IntPtr self, bool bValue) { }

	private static bool _EnablePlayNext(IntPtr self, bool bValue) { }

	private static bool _EnablePlayPrevious(IntPtr self, bool bValue) { }

	private static bool _EnableQueue(IntPtr self, bool bValue) { }

	private static bool _EnableShuffled(IntPtr self, bool bValue) { }

	private static bool _PlaylistDidChange(IntPtr self) { }

	private static bool _PlaylistWillChange(IntPtr self) { }

	private static bool _QueueDidChange(IntPtr self) { }

	private static bool _QueueWillChange(IntPtr self) { }

	private static bool _RegisterSteamMusicRemote(IntPtr self, string pchName) { }

	private static bool _ResetPlaylistEntries(IntPtr self) { }

	private static bool _ResetQueueEntries(IntPtr self) { }

	private static bool _SetCurrentPlaylistEntry(IntPtr self, int nID) { }

	private static bool _SetCurrentQueueEntry(IntPtr self, int nID) { }

	private static bool _SetDisplayName(IntPtr self, string pchDisplayName) { }

	private static bool _SetPlaylistEntry(IntPtr self, int nID, int nPosition, string pchEntryText) { }

	private static bool _SetPNGIcon_64x64(IntPtr self, IntPtr pvBuffer, uint cbBufferLength) { }

	private static bool _SetQueueEntry(IntPtr self, int nID, int nPosition, string pchEntryText) { }

	private static bool _UpdateCurrentEntryCoverArt(IntPtr self, IntPtr pvBuffer, uint cbBufferLength) { }

	private static bool _UpdateCurrentEntryElapsedSeconds(IntPtr self, int nValue) { }

	private static bool _UpdateCurrentEntryText(IntPtr self, string pchText) { }

	private static bool _UpdateLooped(IntPtr self, bool bValue) { }

	private static bool _UpdatePlaybackStatus(IntPtr self, MusicStatus nStatus) { }

	private static bool _UpdateShuffled(IntPtr self, bool bValue) { }

	private static bool _UpdateVolume(IntPtr self, float flValue) { }

	internal ISteamMusicRemote(bool IsGameServer) { }

	internal bool BActivationSuccess(bool bValue) { }

	internal bool BIsCurrentMusicRemote() { }

	internal bool CurrentEntryDidChange() { }

	internal bool CurrentEntryIsAvailable(bool bAvailable) { }

	internal bool CurrentEntryWillChange() { }

	internal bool DeregisterSteamMusicRemote() { }

	internal bool EnableLooped(bool bValue) { }

	internal bool EnablePlaylists(bool bValue) { }

	internal bool EnablePlayNext(bool bValue) { }

	internal bool EnablePlayPrevious(bool bValue) { }

	internal bool EnableQueue(bool bValue) { }

	internal bool EnableShuffled(bool bValue) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool PlaylistDidChange() { }

	internal bool PlaylistWillChange() { }

	internal bool QueueDidChange() { }

	internal bool QueueWillChange() { }

	internal bool RegisterSteamMusicRemote(string pchName) { }

	internal bool ResetPlaylistEntries() { }

	internal bool ResetQueueEntries() { }

	internal bool SetCurrentPlaylistEntry(int nID) { }

	internal bool SetCurrentQueueEntry(int nID) { }

	internal bool SetDisplayName(string pchDisplayName) { }

	internal bool SetPlaylistEntry(int nID, int nPosition, string pchEntryText) { }

	internal bool SetPNGIcon_64x64(IntPtr pvBuffer, uint cbBufferLength) { }

	internal bool SetQueueEntry(int nID, int nPosition, string pchEntryText) { }

	internal static IntPtr SteamAPI_SteamMusicRemote_v001() { }

	internal bool UpdateCurrentEntryCoverArt(IntPtr pvBuffer, uint cbBufferLength) { }

	internal bool UpdateCurrentEntryElapsedSeconds(int nValue) { }

	internal bool UpdateCurrentEntryText(string pchText) { }

	internal bool UpdateLooped(bool bValue) { }

	internal bool UpdatePlaybackStatus(MusicStatus nStatus) { }

	internal bool UpdateShuffled(bool bValue) { }

	internal bool UpdateVolume(float flValue) { }

}

