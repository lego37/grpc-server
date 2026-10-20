namespace UnityEngine.Rendering.HighDefinition;

[VolumeComponentMenuForRenderPipeline("Lighting/Indirect Lighting Controller", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class IndirectLightingController : VolumeComponent
{
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	internal sealed class LightLayerEnumParameter : VolumeParameter<LightLayerEnum>
	{

		public LightLayerEnumParameter(LightLayerEnum value, bool overrideState = false) { }

	}

	[FormerlySerializedAs("indirectDiffuseIntensity")]
	public MinFloatParameter indirectDiffuseLightingMultiplier; //Field offset: 0x38
	public LightLayerEnumParameter indirectDiffuseLightingLayers; //Field offset: 0x40
	public MinFloatParameter reflectionLightingMultiplier; //Field offset: 0x48
	public LightLayerEnumParameter reflectionLightingLayers; //Field offset: 0x50
	[FormerlySerializedAs("indirectSpecularIntensity")]
	public MinFloatParameter reflectionProbeIntensityMultiplier; //Field offset: 0x58

	public IndirectLightingController() { }

	public uint GetIndirectDiffuseLightingLayers() { }

	public uint GetReflectionLightingLayers() { }

}

