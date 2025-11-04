namespace Uncapped.UI;

[DefaultMember("Item")]
public class InGamePlayerProfileData : IEnumerable<MatchPlayerProfileModel>, IEnumerable
{
	private MatchPlayerProfileModel[] _matchPlayerProfileModels; //Field offset: 0x10

	public MatchPlayerProfileModel Item
	{
		 get { } //Length: 43
	}

	public int ProfileCount
	{
		 get { } //Length: 26
	}

	public InGamePlayerProfileData(SimPlayersBuffer simPlayers, MatchDataManager matchDataManager) { }

	public MatchPlayerProfileModel get_Item(int index) { }

	public int get_ProfileCount() { }

	private override IEnumerator<MatchPlayerProfileModel> System.Collections.Generic.IEnumerable<Uncapped.UI.MatchPlayerProfileModel>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

