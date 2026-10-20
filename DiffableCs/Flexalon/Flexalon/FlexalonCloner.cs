namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Cloner")]
[HelpURL("https://www.flexalon.com/docs/cloner")]
public class FlexalonCloner : MonoBehaviour
{
	internal enum CloneTypes
	{
		Iterative = 0,
		Random = 1,
	}

	[SerializeField]
	private List<GameObject> _objects; //Field offset: 0x20
	[SerializeField]
	private CloneTypes _cloneType; //Field offset: 0x28
	[SerializeField]
	private uint _count; //Field offset: 0x2C
	[SerializeField]
	private int _randomSeed; //Field offset: 0x30
	[SerializeField]
	private GameObject _dataSource; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private List<GameObject> _clones; //Field offset: 0x40

	public CloneTypes CloneType
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public uint Count
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public GameObject DataSource
	{
		 get { } //Length: 5
		 set { } //Length: 127
	}

	public List<GameObject> Objects
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	public int RandomSeed
	{
		 get { } //Length: 4
		 set { } //Length: 10
	}

	public FlexalonCloner() { }

	private void GenerateClone(int index, IReadOnlyList<Object> data) { }

	private void GenerateIterativeClones() { }

	private void GenerateRandomClones() { }

	public CloneTypes get_CloneType() { }

	public uint get_Count() { }

	public GameObject get_DataSource() { }

	public List<GameObject> get_Objects() { }

	public int get_RandomSeed() { }

	private IReadOnlyList<Object> GetData() { }

	private void HookDataSource() { }

	public void MarkDirty() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_CloneType(CloneTypes value) { }

	public void set_Count(uint value) { }

	public void set_DataSource(GameObject value) { }

	public void set_Objects(List<GameObject> value) { }

	public void set_RandomSeed(int value) { }

	private void UnhookDataSource() { }

}

