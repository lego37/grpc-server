namespace Uncapped;

public class MenuStaticGameDataProvider : IStaticGameDataProvider
{
	private StaticGameData _localMenuStaticGameData; //Field offset: 0x10
	private StaticGameData _serverMenuStaticGameData; //Field offset: 0x18
	private Action<StaticGameData> _staticGameDataUpdated; //Field offset: 0x20

	private override bool Uncapped.IStaticGameDataProvider.HasStaticData
	{
		private get { } //Length: 9
	}

	private override Action<StaticGameData> Uncapped.IStaticGameDataProvider.StaticGameDataUpdated
	{
		private get { } //Length: 5
		private set { } //Length: 82
	}

	public MenuStaticGameDataProvider(GameConfig gameConfig) { }

	private void OnGameConfigUpdated(GameConfig gameConfig) { }

	public void RegisterToGameConfigUpdated(ref Action<GameConfig>& gameConfigUpdated) { }

	private override bool Uncapped.IStaticGameDataProvider.get_HasStaticData() { }

	private override Action<StaticGameData> Uncapped.IStaticGameDataProvider.get_StaticGameDataUpdated() { }

	private override StaticGameData Uncapped.IStaticGameDataProvider.GetStaticGameData(bool temporarilyAllowLocalStaticGameDataAccess) { }

	private override void Uncapped.IStaticGameDataProvider.set_StaticGameDataUpdated(Action<StaticGameData> value) { }

}

