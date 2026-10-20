namespace SpriteShadersUltimate.Demo;

public class Demo_FloatPicker : MonoBehaviour
{
	public Material targetMaterial; //Field offset: 0x20
	public string propertyName; //Field offset: 0x28
	private Slider slider; //Field offset: 0x30

	public Demo_FloatPicker() { }

	public void LoadFloat(float floatValue) { }

	public void SetTarget(Material newMaterial, string newProperty, string shaderName) { }

	public void SliderChanged() { }

	private void Start() { }

	public void UpdateFloat(float floatValue) { }

}

