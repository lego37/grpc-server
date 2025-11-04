namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), False, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\LightDefinition.cs")]
internal struct EnvLightData
{
	public uint lightLayers; //Field offset: 0x0
	public Vector3 capturePositionRWS; //Field offset: 0x4
	public EnvShapeType influenceShapeType; //Field offset: 0x10
	public Vector3 proxyExtents; //Field offset: 0x14
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public float minProjectionDistance; //Field offset: 0x20
	public Vector3 proxyPositionRWS; //Field offset: 0x24
	public Vector3 proxyForward; //Field offset: 0x30
	public Vector3 proxyUp; //Field offset: 0x3C
	public Vector3 proxyRight; //Field offset: 0x48
	public Vector3 influencePositionRWS; //Field offset: 0x54
	public Vector3 influenceForward; //Field offset: 0x60
	public Vector3 influenceUp; //Field offset: 0x6C
	public Vector3 influenceRight; //Field offset: 0x78
	public Vector3 influenceExtents; //Field offset: 0x84
	public Vector3 blendDistancePositive; //Field offset: 0x90
	public Vector3 blendDistanceNegative; //Field offset: 0x9C
	public Vector3 blendNormalDistancePositive; //Field offset: 0xA8
	public Vector3 blendNormalDistanceNegative; //Field offset: 0xB4
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public Vector3 boxSideFadePositive; //Field offset: 0xC0
	[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
	public Vector3 boxSideFadeNegative; //Field offset: 0xCC
	public float weight; //Field offset: 0xD8
	public float multiplier; //Field offset: 0xDC
	public float rangeCompressionFactorCompensation; //Field offset: 0xE0
	public float roughReflections; //Field offset: 0xE4
	public float distanceBasedRoughness; //Field offset: 0xE8
	public int envIndex; //Field offset: 0xEC
	public Vector4 L0L1; //Field offset: 0xF0
	public Vector4 L2_1; //Field offset: 0x100
	public float L2_2; //Field offset: 0x110
	public int normalizeWithAPV; //Field offset: 0x114
	public Vector2 padding; //Field offset: 0x118

}

