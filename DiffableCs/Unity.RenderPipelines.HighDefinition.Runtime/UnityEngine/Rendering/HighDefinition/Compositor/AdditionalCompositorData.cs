namespace UnityEngine.Rendering.HighDefinition.Compositor;

[AddComponentMenu(null)]
internal class AdditionalCompositorData : MonoBehaviour
{
	public Texture clearColorTexture; //Field offset: 0x20
	public RenderTexture clearDepthTexture; //Field offset: 0x28
	public bool clearAlpha; //Field offset: 0x30
	public BackgroundFitMode imageFitMode; //Field offset: 0x34
	public List<CompositionFilter> layerFilters; //Field offset: 0x38
	public float alphaMax; //Field offset: 0x40
	public float alphaMin; //Field offset: 0x44

	public AdditionalCompositorData() { }

	public void Init(List<CompositionFilter> layerFilters, bool clearAlpha) { }

	public void ResetData() { }

}

