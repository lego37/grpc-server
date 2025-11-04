namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\LightLoop\\LightLoop.cs")]
internal enum LightFeatureFlags
{
	Punctual = 4096,
	Area = 8192,
	Directional = 16384,
	Env = 32768,
	Sky = 65536,
	SSRefraction = 131072,
	SSReflection = 262144,
}

