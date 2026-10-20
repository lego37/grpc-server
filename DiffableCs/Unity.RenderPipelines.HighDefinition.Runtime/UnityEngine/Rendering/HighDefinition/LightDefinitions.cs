namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\LightLoop\\LightLoop.cs")]
internal class LightDefinitions
{
	public static float s_ViewportScaleZ; //Field offset: 0x0
	public static int s_UseLeftHandCameraSpace; //Field offset: 0x4
	public static int s_TileSizeFptl; //Field offset: 0x8
	public static int s_TileSizeClustered; //Field offset: 0xC
	public static int s_TileSizeBigTile; //Field offset: 0x10
	public static int s_TileIndexMask; //Field offset: 0x14
	public static int s_TileIndexShiftX; //Field offset: 0x18
	public static int s_TileIndexShiftY; //Field offset: 0x1C
	public static int s_TileIndexShiftEye; //Field offset: 0x20
	public static int s_NumFeatureVariants; //Field offset: 0x24
	public static uint s_LightFeatureMaskFlags; //Field offset: 0x28
	public static uint s_LightFeatureMaskFlagsOpaque; //Field offset: 0x2C
	public static uint s_LightFeatureMaskFlagsTransparent; //Field offset: 0x30
	public static uint s_MaterialFeatureMaskFlags; //Field offset: 0x34
	public static uint s_RayTracedScreenSpaceShadowFlag; //Field offset: 0x38
	public static uint s_ScreenSpaceColorShadowFlag; //Field offset: 0x3C
	public static uint s_InvalidScreenSpaceShadow; //Field offset: 0x40
	public static uint s_ScreenSpaceShadowIndexMask; //Field offset: 0x44
	public static int s_ContactShadowFadeBits; //Field offset: 0x48
	public static int s_ContactShadowMaskBits; //Field offset: 0x4C
	public static int s_ContactShadowFadeMask; //Field offset: 0x50
	public static int s_ContactShadowMaskMask; //Field offset: 0x54

	private static LightDefinitions() { }

	public LightDefinitions() { }

}

