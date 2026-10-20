namespace SpriteShadersUltimate.Demo;

public class Demo_VectorPicker : MonoBehaviour
{
	public Material targetMaterial; //Field offset: 0x20
	public string propertyName; //Field offset: 0x28
	private Slider slider1; //Field offset: 0x30
	private Slider slider2; //Field offset: 0x38

	public Demo_VectorPicker() { }

	public void LoadVector(Vector2 vectorValue) { }

	private void SetSliderValue(Slider toSlider, float toValue) { }

	public void SetTarget(Material newMaterial, string newProperty, string shaderName) { }

	public void SliderChanged() { }

	private void Start() { }

	public void UpdateVector(Vector2 vectorValue) { }

}

