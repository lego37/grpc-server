namespace Uncapped;

[CreateAssetMenu(fileName = "MatchmakingRegionManagementConfigDefinition", menuName = "Scriptable Objects/Matchmaking Region Management Configuration")]
public class MatchmakingRegionManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private MatchmakingRegionMapping[] _matchmakingRegionMappings; //Field offset: 0x18

	public MatchmakingRegionMapping[] MatchmakingRegionMappings
	{
		 get { } //Length: 5
	}

	public MatchmakingRegionManagementConfigDefinition() { }

	public MatchmakingRegionMapping[] get_MatchmakingRegionMappings() { }

	public MatchmakingRegionManagementConfig ToProto() { }

}

