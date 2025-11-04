namespace Uncapped;

[CreateAssetMenu(fileName = "GameModeConfig", menuName = "Scriptable Objects/Game Data/GameModeConfig")]
public class GameModeConfig : ScriptableObject
{
	public GameMode GameMode; //Field offset: 0x18
	public GameDataConverter GameDataProvider; //Field offset: 0x20
	public GameSceneSO PrimaryGameScene; //Field offset: 0x28
	public GameSceneSO[] AlternateScenes; //Field offset: 0x30

	public GameModeConfig() { }

}

