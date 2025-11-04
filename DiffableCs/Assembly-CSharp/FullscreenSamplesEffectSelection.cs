//Type is in global namespace

[ExecuteInEditMode]
public class FullscreenSamplesEffectSelection : MonoBehaviour
{
	internal enum FullscreenEffectsEnum
	{
		None = 0,
		EdgeDetection = 1,
		Highlight = 2,
		Sobel = 3,
		SpeedLines = 4,
		NightVision = 5,
		CustomNightSky = 6,
		RainOnCamera = 7,
		ColorblindnessFilter = 8,
	}

	internal enum TimeOfDayEnum
	{
		Day = 0,
		Night = 1,
	}

	public FullscreenEffectsEnum fullscreenEffect; //Field offset: 0x20
	private int numberOfEffects; //Field offset: 0x24
	private string prefabPath; //Field offset: 0x28
	public GameObject[] effectPrefabs; //Field offset: 0x30
	private GameObject prefab; //Field offset: 0x38
	private object prefabToInstantiate; //Field offset: 0x40
	public string infos; //Field offset: 0x48
	private bool needUpdate; //Field offset: 0x50
	public TextMesh infoText; //Field offset: 0x58
	private bool toggleEffect; //Field offset: 0x60
	private bool horizontalAxisInUse; //Field offset: 0x61
	private bool verticalAxisInUse; //Field offset: 0x62
	private float horizontalAxis; //Field offset: 0x64
	private float verticalAxis; //Field offset: 0x68
	private bool spaceToggle; //Field offset: 0x6C
	public bool useAttachedDayNightProfile; //Field offset: 0x6D
	public TimeOfDayEnum timeOfDay; //Field offset: 0x70
	public Volume sceneVolume; //Field offset: 0x78
	public VolumeProfile dayVolumeProfile; //Field offset: 0x80
	public VolumeProfile nightVolumeProfile; //Field offset: 0x88
	public Light directionalLight; //Field offset: 0x90

	public FullscreenSamplesEffectSelection() { }

	private void InstantiateNewEffect(int index) { }

	private void OnValidate() { }

	private void RemoveEffect() { }

	private void SwitchEffect() { }

	private void Update() { }

}

