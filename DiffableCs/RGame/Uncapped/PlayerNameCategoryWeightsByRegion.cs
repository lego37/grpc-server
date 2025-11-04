namespace Uncapped;

public class PlayerNameCategoryWeightsByRegion
{
	[SerializeField]
	private Region _region; //Field offset: 0x10
	[SerializeField]
	private PlayerNameCategoryWeight[] _weights; //Field offset: 0x18

	public Region Region
	{
		 get { } //Length: 112
	}

	public PlayerNameCategoryWeight[] Weights
	{
		 get { } //Length: 5
	}

	public PlayerNameCategoryWeightsByRegion() { }

	public Region get_Region() { }

	public PlayerNameCategoryWeight[] get_Weights() { }

	public PlayerNameCategoryWeightsByRegion ToProto() { }

}

