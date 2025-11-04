namespace Uncapped;

public class TooltipUnitUnlocks : MonoBehaviour
{
	private const int MaxUnlocks = 3; //Field offset: 0x0
	[SerializeField]
	private Image[] _unitImages; //Field offset: 0x20

	public TooltipUnitUnlocks() { }

	public bool UpdateUnlocks(List<ICreateUnitDeckAbility> unitUnlocks) { }

}

