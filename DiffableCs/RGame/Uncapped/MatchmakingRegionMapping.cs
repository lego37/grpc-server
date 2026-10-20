namespace Uncapped;

public class MatchmakingRegionMapping
{
	[SerializeField]
	private string _countryCode; //Field offset: 0x10
	[SerializeField]
	private Region _matchmakingRegion; //Field offset: 0x18

	public string CountryCode
	{
		 get { } //Length: 5
	}

	public Region MatchmakingRegion
	{
		 get { } //Length: 4
	}

	public MatchmakingRegionMapping() { }

	public string get_CountryCode() { }

	public Region get_MatchmakingRegion() { }

	public MatchmakingRegionMapping ToProto() { }

}

