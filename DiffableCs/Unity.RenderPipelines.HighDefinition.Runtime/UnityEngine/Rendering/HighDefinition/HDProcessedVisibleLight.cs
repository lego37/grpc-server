namespace UnityEngine.Rendering.HighDefinition;

internal struct HDProcessedVisibleLight
{
	public int dataIndex; //Field offset: 0x0
	public GPULightType gpuLightType; //Field offset: 0x4
	public HDLightType lightType; //Field offset: 0x8
	public float lightDistanceFade; //Field offset: 0xC
	public float lightVolumetricDistanceFade; //Field offset: 0x10
	public float distanceToCamera; //Field offset: 0x14
	public ShadowMapFlags shadowMapFlags; //Field offset: 0x18
	public bool isBakedShadowMask; //Field offset: 0x1C

}

