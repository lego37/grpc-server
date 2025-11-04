namespace UnityEngine.Rendering.HighDefinition;

internal struct PunctualShadowProperties
{
	public bool isSpot; //Field offset: 0x0
	public bool softShadow; //Field offset: 0x1
	public int lightIndex; //Field offset: 0x4
	public float lightRadius; //Field offset: 0x8
	public float lightConeAngle; //Field offset: 0xC
	public Vector3 lightPosition; //Field offset: 0x10
	public int kernelSize; //Field offset: 0x1C
	public bool distanceBasedDenoiser; //Field offset: 0x20

}

