namespace SpriteShadersUltimate;

public class ShaderFaderSSU : MonoBehaviour
{
	public bool automaticFading; //Field offset: 0x20
	public bool isFaded; //Field offset: 0x21
	[Range(0, 1)]
	public float fadeValue; //Field offset: 0x24
	[Min(0.01)]
	public float duration; //Field offset: 0x28
	public bool unscaledTime; //Field offset: 0x2C
	public AnimationCurve fadeCurve; //Field offset: 0x30
	public bool getChildObjects; //Field offset: 0x38
	public bool poolMaterials; //Field offset: 0x39
	public List<Renderer> renderers; //Field offset: 0x40
	public List<Graphic> graphics; //Field offset: 0x48
	public List<FloatFaderSSU> floatProperties; //Field offset: 0x50
	public List<VectorFaderSSU> vectorProperties; //Field offset: 0x58
	public List<ColorFaderSSU> colorProperties; //Field offset: 0x60
	private HashSet<Material> materials; //Field offset: 0x68
	private Dictionary<Material, Material> materialPool; //Field offset: 0x70
	private float lastFadeValue; //Field offset: 0x78

	public ShaderFaderSSU() { }

	private float ApplyTimeRange(float fadeFactor, float fromTime, float toTime) { }

	private void GetMaterialFromGraphic(Graphic graphic) { }

	private void GetMaterialFromRenderer(Renderer renderer) { }

	private Material InstantiateMaterial(Material sharedMaterial) { }

	public void ReloadMaterials() { }

	private void Start() { }

	private void Update() { }

	public void UpdateMaterials() { }

	public void UpdateSingleMaterial(Material mat, float fadeFactor) { }

}

