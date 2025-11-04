namespace UnityEngine.Rendering.HighDefinition;

public class ShaderConfig
{
	public const int k_XRMaxViewsForCBuffer = 2; //Field offset: 0x0
	public static int s_CameraRelativeRendering; //Field offset: 0x0
	public const int LightClusterMaxCellElementCount = 24; //Field offset: 0x0
	public static int s_PreExposition; //Field offset: 0x4
	public static int s_XrMaxViews; //Field offset: 0x8
	public static int s_PrecomputedAtmosphericAttenuation; //Field offset: 0xC
	public static int s_AreaLights; //Field offset: 0x10
	public static int s_BarnDoor; //Field offset: 0x14
	public static bool s_GlobalMipBias; //Field offset: 0x18
	public static int FPTLMaxLightCount; //Field offset: 0x1C
	public static int PathTracingMaxLightCount; //Field offset: 0x20

	private static ShaderConfig() { }

	public ShaderConfig() { }

}

