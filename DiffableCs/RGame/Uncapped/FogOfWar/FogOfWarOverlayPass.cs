namespace Uncapped.FogOfWar;

[VolumeComponentMenu("FogOfWarVisualPass")]
public sealed class FogOfWarOverlayPass : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	private static readonly int MainTex; //Field offset: 0x0
	private static readonly int SkyboxTex; //Field offset: 0x4
	private static readonly int ClearFogTex; //Field offset: 0x8
	private static readonly int FogColorTex; //Field offset: 0xC
	private static readonly int FogColorTexScale; //Field offset: 0x10
	private static readonly int MainFogColor; //Field offset: 0x14
	private static readonly int MapOffset; //Field offset: 0x18
	private static readonly int MapSize; //Field offset: 0x1C
	private static readonly int FogTextureSize; //Field offset: 0x20
	private static readonly int VisibilityTex; //Field offset: 0x24
	private static readonly int FlowMap; //Field offset: 0x28
	private static readonly int FlowStrength; //Field offset: 0x2C
	private static readonly int MapEdgeThickness; //Field offset: 0x30
	private static readonly int WorldSpaceYThreshold; //Field offset: 0x34
	public ColorParameter FogColor; //Field offset: 0x48
	public TextureParameter FogColorTexture; //Field offset: 0x50
	public FloatParameter FogColorTextureScale; //Field offset: 0x58
	public FloatParameter FogColorTextureHeight; //Field offset: 0x60
	public TextureParameter FogFlowMap; //Field offset: 0x68
	public FloatParameter FogFlowStrength; //Field offset: 0x70
	[Tooltip("The distance, in world space units, of interpolated fog of war region on the edge of the map")]
	public FloatParameter MapEdgeBlendingThickness; //Field offset: 0x78
	public FloatParameter HeightThreshold; //Field offset: 0x80
	private FogOfWarManager _fowManager; //Field offset: 0x88
	private OverlayFogPreview _preview; //Field offset: 0x90
	private Material _material; //Field offset: 0x98

	public virtual CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	private bool IsPreviewActive
	{
		private get { } //Length: 3
	}

	private static FogOfWarOverlayPass() { }

	public FogOfWarOverlayPass() { }

	public virtual void Cleanup() { }

	public virtual CustomPostProcessInjectionPoint get_injectionPoint() { }

	private bool get_IsPreviewActive() { }

	public override bool IsActive() { }

	public virtual void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	private bool SetActiveGameParameters() { }

	private void SetColor(int id, Color value) { }

	private void SetFloat(int id, float value) { }

	private void SetTexture(int id, Texture value) { }

	public virtual void Setup() { }

	private void SetVector(int id, Vector4 value) { }

}

