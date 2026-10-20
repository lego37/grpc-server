namespace Uncapped;

public class DoozyPerfTest : MonoBehaviour
{
	public RectTransform Root; //Field offset: 0x20
	public GameObject PrefabToTest; //Field offset: 0x28
	public int NumberOfInstances; //Field offset: 0x30
	public float TestFrequence; //Field offset: 0x34
	private List<UIContainer> _uicontainers; //Field offset: 0x38
	private float _nextShowTime; //Field offset: 0x40

	public DoozyPerfTest() { }

	protected void Start() { }

	protected void Update() { }

}

