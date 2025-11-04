namespace Uncapped;

public class CapacityBarView : MonoBehaviour
{
	public SpriteRenderer BackGround; //Field offset: 0x20
	public float BorderSizeY; //Field offset: 0x28
	public float BorderSizeX; //Field offset: 0x2C
	public GameObject Pip; //Field offset: 0x30
	private Unit _unit; //Field offset: 0x38
	private List<GameObject> _pips; //Field offset: 0x40

	public uint EntityId
	{
		 get { } //Length: 29
	}

	public CapacityBarView() { }

	protected void Awake() { }

	public uint get_EntityId() { }

	public void RefreshUI(LoadCapacity loadCapacity) { }

	public void UpdateVisual(LoadCapacity loadCapacity) { }

}

