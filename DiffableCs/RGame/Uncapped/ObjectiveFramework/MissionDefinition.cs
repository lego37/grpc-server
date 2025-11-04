namespace Uncapped.ObjectiveFramework;

[CreateAssetMenu(fileName = "MissionDefinition", menuName = "ObjectiveFramework/Mission Definition", order = 1)]
[Inspectable]
public class MissionDefinition : ScriptableObject
{
	public GameDataConverter GameMode; //Field offset: 0x18
	public GameSceneSO GameScene; //Field offset: 0x20
	public AssetReference MissionMusic; //Field offset: 0x28
	public AssetReference TaskCompleteSFX; //Field offset: 0x30
	public IntKey<ColorType> TaskPendingColor; //Field offset: 0x38
	public IntKey<ColorType> TaskCompleteColor; //Field offset: 0x3C

	public MissionDefinition() { }

}

