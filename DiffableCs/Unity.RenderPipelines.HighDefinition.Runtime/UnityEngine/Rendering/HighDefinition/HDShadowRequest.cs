namespace UnityEngine.Rendering.HighDefinition;

internal class HDShadowRequest
{
	public Matrix4x4 view; //Field offset: 0x10
	public Matrix4x4 deviceProjectionYFlip; //Field offset: 0x50
	public Matrix4x4 deviceProjection; //Field offset: 0x90
	public Matrix4x4 projection; //Field offset: 0xD0
	public BatchCullingProjectionType projectionType; //Field offset: 0x110
	public Matrix4x4 shadowToWorld; //Field offset: 0x114
	public Vector3 position; //Field offset: 0x154
	public Vector4 zBufferParam; //Field offset: 0x160
	public Rect dynamicAtlasViewport; //Field offset: 0x170
	public Rect cachedAtlasViewport; //Field offset: 0x180
	public bool zClip; //Field offset: 0x190
	public Vector4[] frustumPlanes; //Field offset: 0x198
	public int shadowIndex; //Field offset: 0x1A0
	public ShadowMapType shadowMapType; //Field offset: 0x1A4
	public int lightIndex; //Field offset: 0x1A8
	public ShadowSplitData splitData; //Field offset: 0x1AC
	public float normalBias; //Field offset: 0x2A8
	public float worldTexelSize; //Field offset: 0x2AC
	public float slopeBias; //Field offset: 0x2B0
	public float shadowSoftness; //Field offset: 0x2B4
	public int blockerSampleCount; //Field offset: 0x2B8
	public int filterSampleCount; //Field offset: 0x2BC
	public float minFilterSize; //Field offset: 0x2C0
	public float kernelSize; //Field offset: 0x2C4
	public float lightAngle; //Field offset: 0x2C8
	public float maxDepthBias; //Field offset: 0x2CC
	public Vector4 evsmParams; //Field offset: 0x2D0
	public bool shouldUseCachedShadowData; //Field offset: 0x2E0
	public bool shouldRenderCachedComponent; //Field offset: 0x2E1
	public HDShadowData cachedShadowData; //Field offset: 0x2E4
	public bool isInCachedAtlas; //Field offset: 0x3B4
	public bool isMixedCached; //Field offset: 0x3B5

	public HDShadowRequest() { }

}

