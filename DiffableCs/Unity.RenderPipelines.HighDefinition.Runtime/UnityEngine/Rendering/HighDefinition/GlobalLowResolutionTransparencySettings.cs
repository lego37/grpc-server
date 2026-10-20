namespace UnityEngine.Rendering.HighDefinition;

public struct GlobalLowResolutionTransparencySettings
{
	public bool enabled; //Field offset: 0x0
	public bool checkerboardDepthBuffer; //Field offset: 0x1
	public LowResTransparentUpsample upsampleType; //Field offset: 0x2

	internal static GlobalLowResolutionTransparencySettings NewDefault() { }

}

