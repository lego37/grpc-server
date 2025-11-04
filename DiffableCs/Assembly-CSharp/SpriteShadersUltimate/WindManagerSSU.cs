namespace SpriteShadersUltimate;

public class WindManagerSSU : MonoBehaviour
{
	[Header("Settings:")]
	[Tooltip("Smaller values will result in more frequent changes in wind.")]
	public float windNoiseScale; //Field offset: 0x20
	private float lastWindNoiseScale; //Field offset: 0x24
	[Tooltip("Speed at which the wind pattern moves horizontally.")]
	public float windNoiseSpeed; //Field offset: 0x28
	[Tooltip("The wind intensity will be between this value and 'Wind Intensity To'.")]
	public float windIntensityFrom; //Field offset: 0x2C
	private float lastWindIntensityFrom; //Field offset: 0x30
	[Tooltip("The wind intensity will be between this value and 'Wind Intensity From'.")]
	public float windIntensityTo; //Field offset: 0x34
	private float lastWindIntensityTo; //Field offset: 0x38
	private float currentTime; //Field offset: 0x3C

	public WindManagerSSU() { }

	private void FixedUpdate() { }

	public void ModifyIfChanged(ref float currentValue, ref float oldValue, string globalShaderName) { }

	private void Start() { }

}

