namespace Uncapped;

public struct FactionPlaylist
{
	public IntKey<FactionType> Faction; //Field offset: 0x0
	public LocalizedString FactionPlaylistName; //Field offset: 0x8
	public AudioContainer LobbyPlaylist; //Field offset: 0x10
	public AudioContainer InGamePlaylist; //Field offset: 0x18

}

