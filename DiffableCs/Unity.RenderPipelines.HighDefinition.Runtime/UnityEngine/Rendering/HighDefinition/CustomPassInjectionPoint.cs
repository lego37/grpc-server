namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\RenderPipeline\\RenderPass\\CustomPass\\CustomPassInjectionPoint.cs")]
public enum CustomPassInjectionPoint
{
	BeforeRendering = 0,
	AfterOpaqueDepthAndNormal = 5,
	AfterOpaqueAndSky = 6,
	BeforePreRefraction = 4,
	BeforeTransparent = 1,
	BeforePostProcess = 2,
	AfterPostProcess = 3,
}

