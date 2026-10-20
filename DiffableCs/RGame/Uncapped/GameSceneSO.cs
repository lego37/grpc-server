namespace Uncapped;

[CreateAssetMenu(fileName = "GameScene", menuName = "Scene Data/GameSceneSO")]
public class GameSceneSO : DescriptionBaseSO
{
	internal enum GameSceneType
	{
		Map = 0,
		Menu = 1,
		Initialisation = 2,
		PersistentManagers = 3,
	}

	[SerializeField]
	private GameSceneType _sceneType; //Field offset: 0x28
	public AssetReference SceneAddress; //Field offset: 0x30
	public AssetReference MetaData; //Field offset: 0x38
	public AssetReferenceT<TimelineAsset> InGameUITimeline; //Field offset: 0x40

	public GameSceneType SceneType
	{
		 get { } //Length: 4
	}

	public GameSceneSO() { }

	public GameSceneType get_SceneType() { }

}

