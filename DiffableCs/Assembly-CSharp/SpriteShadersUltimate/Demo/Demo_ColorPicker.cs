namespace SpriteShadersUltimate.Demo;

public class Demo_ColorPicker : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Material targetMaterial; //Field offset: 0x20
	public string propertyName; //Field offset: 0x28
	private RectTransform colorArea; //Field offset: 0x30
	private Slider brightnessSlider; //Field offset: 0x38
	private RectTransform dotRect; //Field offset: 0x40
	private Image dotImage; //Field offset: 0x48
	private bool isHovered; //Field offset: 0x50
	private bool isDragging; //Field offset: 0x51
	private float lastHue; //Field offset: 0x54
	private float lastSaturation; //Field offset: 0x58
	private float maxBrightness; //Field offset: 0x5C

	public Demo_ColorPicker() { }

	public void LoadColor(Color color) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public void SetTarget(Material newMaterial, string newProperty, string shaderName) { }

	public void SliderChanged() { }

	private void Start() { }

	private void Update() { }

	public void UpdateColor(float hue, float saturation) { }

}

