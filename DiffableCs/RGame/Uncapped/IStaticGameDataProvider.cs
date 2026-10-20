namespace Uncapped;

public interface IStaticGameDataProvider
{

	public bool HasStaticData
	{
		 get { } //Length: 0
	}

	public Action<StaticGameData> StaticGameDataUpdated
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_HasStaticData() { }

	public Action<StaticGameData> get_StaticGameDataUpdated() { }

	public StaticGameData GetStaticGameData(bool temporarilyAllowLocalStaticGameDataAccess = false) { }

	public void set_StaticGameDataUpdated(Action<StaticGameData> value) { }

}

