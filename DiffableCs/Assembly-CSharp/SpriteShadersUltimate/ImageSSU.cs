namespace SpriteShadersUltimate;

public class ImageSSU : InstancerSSU
{
	[Tooltip("Enable this if the size of the RectTransform will change.")]
	public bool updateChanges; //Field offset: 0x28
	private RectTransform rectTransform; //Field offset: 0x30
	private int rectWidthID; //Field offset: 0x38
	private int rectHeightID; //Field offset: 0x3C
	private Vector2 lastSizeDelta; //Field offset: 0x40

	public ImageSSU() { }

	private void Awake() { }

	private void Start() { }

	private void Update() { }

	public void UpdateMaterial() { }

}

