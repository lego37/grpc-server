//Type is in global namespace

[ExecuteInEditMode]
public class SamplesShowcase : MonoBehaviour
{
	public string headline; //Field offset: 0x20
	public Color headlineColor; //Field offset: 0x28
	public Color linkColor; //Field offset: 0x38
	public TextAsset SamplesDescriptions; //Field offset: 0x48
	public GameObject[] samplesPrefabs; //Field offset: 0x50
	public int currentIndex; //Field offset: 0x58
	private object currentPrefab; //Field offset: 0x60
	private int prefabIndex; //Field offset: 0x68
	public GameObject instantiatedPrefab; //Field offset: 0x70
	private bool needUpdate; //Field offset: 0x78

	public SamplesShowcase() { }

	private void CleanChildren() { }

	private void InstantiateSample(int index) { }

	private void OnValidate() { }

	private void Start() { }

	private void SwitchEffect() { }

	private void Update() { }

}

