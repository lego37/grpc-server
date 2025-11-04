namespace Uncapped;

[CreateAssetMenu(fileName = "FactionPlaylist", menuName = "Scriptable Objects/Sound/Faction Playlist")]
public class FactionPlaylistSetup : ScriptableObject
{
	public FactionPlaylist[] FactionPlaylists; //Field offset: 0x18

	public FactionPlaylistSetup() { }

}

