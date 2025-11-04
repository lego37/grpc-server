namespace UnityEngine.Rendering.HighDefinition;

[Flags]
[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Debug\\LightingDebug.cs")]
public enum DebugLightFilterMode
{
	None = 0,
	DirectDirectional = 1,
	DirectPunctual = 2,
	DirectRectangle = 4,
	DirectTube = 8,
	DirectSpotCone = 16,
	DirectSpotPyramid = 32,
	DirectSpotBox = 64,
	IndirectReflectionProbe = 128,
	IndirectPlanarProbe = 256,
}

