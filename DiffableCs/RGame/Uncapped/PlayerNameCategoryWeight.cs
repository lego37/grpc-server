namespace Uncapped;

public class PlayerNameCategoryWeight
{
	[SerializeField]
	private PlayerNameCategory _nameCategory; //Field offset: 0x10
	[SerializeField]
	private uint _weight; //Field offset: 0x14

	public PlayerNameCategory NameCategory
	{
		 get { } //Length: 112
	}

	public uint Weight
	{
		 get { } //Length: 4
	}

	public PlayerNameCategoryWeight() { }

	public PlayerNameCategory get_NameCategory() { }

	public uint get_Weight() { }

	public PlayerNameCategoryWeight ToProto() { }

}

