namespace Uncapped;

public class UIFunds : MonoEventProvider
{
	[SerializeField]
	private TMP_Text _primaryFundText; //Field offset: 0x30
	[SerializeField]
	private GameObject _primaryFundContent; //Field offset: 0x38
	[SerializeField]
	private TMP_Text _secondaryFundText; //Field offset: 0x40
	[SerializeField]
	private GameObject _secondaryFundContent; //Field offset: 0x48
	[Header("Supply")]
	[SerializeField]
	protected TMP_Text _supplyCapacityText; //Field offset: 0x50
	[SerializeField]
	protected GameObject _supplyCapacityContent; //Field offset: 0x58
	[Header("Container")]
	[SerializeField]
	[Tooltip("Specificy a gameobject that you would like to be activated/de-activated depending on if there is any funds to show")]
	protected GameObject _showFunds; //Field offset: 0x60
	private int _previousPrimary; //Field offset: 0x68
	private int _previousSecondary; //Field offset: 0x6C
	private float _previousSupply; //Field offset: 0x70

	public UIFunds() { }

	public void UpdateFunds(EntityConfig entityConfig, StaticGameData staticGameData, bool hideZeroValue) { }

	public void UpdateFunds(int primary, int secondary, float supply, bool hideZeroValue) { }

	private void UpdateResource(float value, TMP_Text text, GameObject content, bool hideZeroValue) { }

}

