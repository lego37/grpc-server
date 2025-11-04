namespace UnityEngine.UI.Extensions.ColorPicker;

[ExecuteInEditMode]
[RequireComponent(typeof(BoxSlider), typeof(RawImage))]
public class SVBoxSlider : MonoBehaviour
{
	public ColorPickerControl picker; //Field offset: 0x20
	private BoxSlider slider; //Field offset: 0x28
	private RawImage image; //Field offset: 0x30
	private float lastH; //Field offset: 0x38
	private bool listen; //Field offset: 0x3C

	public RectTransform RectTransform
	{
		 get { } //Length: 141
	}

	public SVBoxSlider() { }

	private void Awake() { }

	public RectTransform get_RectTransform() { }

	private void HSVChanged(float h, float s, float v) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void RegenerateSVTexture() { }

	private void SliderChanged(float saturation, float value) { }

}

