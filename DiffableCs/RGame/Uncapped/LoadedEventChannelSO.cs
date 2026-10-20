namespace Uncapped;

[CreateAssetMenu(menuName = "Events/Scene Loaded Event Channel")]
public class LoadedEventChannelSO : DescriptionBaseSO
{
	public UnityAction<GameSceneSO> OnEventRaised; //Field offset: 0x28

	public LoadedEventChannelSO() { }

	public void RaiseEvent(GameSceneSO scene) { }

}

