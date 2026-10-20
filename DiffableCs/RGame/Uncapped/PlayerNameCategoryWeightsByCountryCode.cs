namespace Uncapped;

public class PlayerNameCategoryWeightsByCountryCode
{
	[SerializeField]
	private string _countryCode; //Field offset: 0x10
	[SerializeField]
	private PlayerNameCategoryWeight[] _weights; //Field offset: 0x18

	public string CountryCode
	{
		 get { } //Length: 5
	}

	public PlayerNameCategoryWeight[] Weights
	{
		 get { } //Length: 5
	}

	public PlayerNameCategoryWeightsByCountryCode() { }

	public string get_CountryCode() { }

	public PlayerNameCategoryWeight[] get_Weights() { }

	public PlayerNameCategoryWeightsByCountryCode ToProto() { }

}

