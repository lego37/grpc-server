namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Debug\\LightingDebug.cs")]
public enum ShadowMapDebugMode
{
	None = 0,
	VisualizePunctualLightAtlas = 1,
	VisualizeDirectionalLightAtlas = 2,
	VisualizeAreaLightAtlas = 3,
	VisualizeCachedPunctualLightAtlas = 4,
	VisualizeCachedAreaLightAtlas = 5,
	VisualizeShadowMap = 6,
	SingleShadow = 7,
}

