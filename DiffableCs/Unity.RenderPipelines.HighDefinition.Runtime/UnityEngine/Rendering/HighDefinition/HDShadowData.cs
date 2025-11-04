namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\Shadow\\HDShadowManager.cs", needAccessors = False)]
internal struct HDShadowData
{
	public Vector3 rot0; //Field offset: 0x0
	public Vector3 rot1; //Field offset: 0xC
	public Vector3 rot2; //Field offset: 0x18
	public Vector3 pos; //Field offset: 0x24
	public Vector4 proj; //Field offset: 0x30
	public Vector2 atlasOffset; //Field offset: 0x40
	public float worldTexelSize; //Field offset: 0x48
	public float normalBias; //Field offset: 0x4C
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public Vector4 zBufferParam; //Field offset: 0x50
	public Vector4 shadowMapSize; //Field offset: 0x60
	public Vector4 shadowFilterParams0; //Field offset: 0x70
	public Vector3 cacheTranslationDelta; //Field offset: 0x80
	public float isInCachedAtlas; //Field offset: 0x8C
	public Matrix4x4 shadowToWorld; //Field offset: 0x90

}

