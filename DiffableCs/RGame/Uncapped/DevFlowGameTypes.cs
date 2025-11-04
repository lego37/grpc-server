namespace Uncapped;

[CreateAssetMenu(fileName = "DevFlowGameTypes", menuName = "Scriptable Objects/Game Data/DevFlowGameTypes")]
public class DevFlowGameTypes : ScriptableObject
{
	public GameSceneSO[] Scenes; //Field offset: 0x18
	public GameDataConverter[] DataProviders; //Field offset: 0x20

	public DevFlowGameTypes() { }

}

