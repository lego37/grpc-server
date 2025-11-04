namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Lighting/WaterRendering", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public sealed class WaterRendering : VolumeComponent
{
	internal enum WaterGridResolution
	{
		VeryLow128 = 128,
		Low256 = 256,
		Medium512 = 512,
		High1024 = 1024,
		Ultra2048 = 2048,
	}

	internal sealed class WaterGridResolutionParameter : VolumeParameter<WaterGridResolution>
	{

		public WaterGridResolutionParameter(WaterGridResolution value, bool overrideState = false) { }

	}

	[Tooltip("When enabled, the water surfaces are rendered.")]
	public BoolParameter enable; //Field offset: 0x38
	[Tooltip("Sets the size of the minimum water grids in meters.")]
	public MinFloatParameter minGridSize; //Field offset: 0x40
	[Tooltip("Sets the size of the maximum water grids in meters.")]
	public MinFloatParameter maxGridSize; //Field offset: 0x48
	[Tooltip("Sets the elevation at which the max grid size is reached.")]
	public MinFloatParameter elevationTransition; //Field offset: 0x50
	[Tooltip("Controls the number of LOD patches that are rendered.")]
	public ClampedIntParameter numLevelOfDetails; //Field offset: 0x58
	[AdditionalProperty]
	[Tooltip("Sets the maximum tessellation factor for the water surface.")]
	public ClampedFloatParameter maxTessellationFactor; //Field offset: 0x60
	[AdditionalProperty]
	[Tooltip(" Sets the distance at which the tessellation factor start to lower.")]
	public MinFloatParameter tessellationFactorFadeStart; //Field offset: 0x68
	[AdditionalProperty]
	[Tooltip("Sets the range at which the tessellation factor reaches zero.")]
	public MinFloatParameter tessellationFactorFadeRange; //Field offset: 0x70
	[Tooltip("Controls the influence of the ambient light probe on the water surfaces.")]
	public ClampedFloatParameter ambientProbeDimmer; //Field offset: 0x78

	private WaterRendering() { }

}

