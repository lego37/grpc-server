namespace Uncapped;

public class TooltipUnitCasters : MonoBehaviour
{
	private const int MaxUnlocks = 3; //Field offset: 0x0
	[SerializeField]
	private Image[] _unitImages; //Field offset: 0x20

	public TooltipUnitCasters() { }

	public bool UpdateCasters(List<ICreateUnitDeckAbility> unitCasters) { }

}

