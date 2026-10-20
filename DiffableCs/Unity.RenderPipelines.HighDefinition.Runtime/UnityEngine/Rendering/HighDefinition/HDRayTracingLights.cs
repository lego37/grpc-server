namespace UnityEngine.Rendering.HighDefinition;

internal class HDRayTracingLights
{
	public List<HDLightRenderEntity> hdPointLightArray; //Field offset: 0x10
	public List<HDLightRenderEntity> hdLineLightArray; //Field offset: 0x18
	public List<HDLightRenderEntity> hdRectLightArray; //Field offset: 0x20
	public List<HDLightRenderEntity> hdLightEntityArray; //Field offset: 0x28
	public List<HDAdditionalLightData> hdDirectionalLightArray; //Field offset: 0x30
	public List<HDProbe> reflectionProbeArray; //Field offset: 0x38
	public int lightCount; //Field offset: 0x40

	public HDRayTracingLights() { }

	internal void Reset() { }

}

