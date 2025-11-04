namespace Uncapped.UI;

public class UIMatchMakingSetting : UIObject, IInjectMenuDependencies, ICreateHandler
{
	internal struct GameSceneAssetDisplayNamePair
	{
		public GameSceneSO GameSceneAsset; //Field offset: 0x0
		public string MapDisplayName; //Field offset: 0x8

	}

	[SerializeField]
	private TextMeshProUGUI _queueCountText; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI _serverTimeTravelText; //Field offset: 0x40
	[SerializeField]
	private TextMeshProUGUI _abPracticeText; //Field offset: 0x48
	[SerializeField]
	private TextMeshProUGUI _abQuestGroupText; //Field offset: 0x50
	[SerializeField]
	private TextMeshProUGUI _ratingAndVarianceText; //Field offset: 0x58
	[SerializeField]
	private GameSceneAssetDisplayNamePair[] _gameSceneAssetDisplayNamePairs; //Field offset: 0x60
	private ServiceManager _serviceManager; //Field offset: 0x68

	public UIMatchMakingSetting() { }

	private string BuildMatchMakingQueueCountText() { }

	public override void Create() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected void Update() { }

	private void UpdateMatchMakingQueueCount() { }

}

