namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Post-processing/Color Curves", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class ColorCurves : VolumeComponent, IPostProcessComponent
{
	public TextureCurveParameter master; //Field offset: 0x38
	public TextureCurveParameter red; //Field offset: 0x40
	public TextureCurveParameter green; //Field offset: 0x48
	public TextureCurveParameter blue; //Field offset: 0x50
	public TextureCurveParameter hueVsHue; //Field offset: 0x58
	public TextureCurveParameter hueVsSat; //Field offset: 0x60
	public TextureCurveParameter satVsSat; //Field offset: 0x68
	public TextureCurveParameter lumVsSat; //Field offset: 0x70
	[SerializeField]
	private int m_SelectedCurve; //Field offset: 0x78

	public ColorCurves() { }

	public override bool IsActive() { }

}

