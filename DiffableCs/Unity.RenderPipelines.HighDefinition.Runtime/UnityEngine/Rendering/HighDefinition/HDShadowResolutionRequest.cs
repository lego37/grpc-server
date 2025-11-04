namespace UnityEngine.Rendering.HighDefinition;

internal class HDShadowResolutionRequest
{
	public Rect dynamicAtlasViewport; //Field offset: 0x10
	public Rect cachedAtlasViewport; //Field offset: 0x20
	public Vector2 resolution; //Field offset: 0x30
	public ShadowMapType shadowMapType; //Field offset: 0x38

	public HDShadowResolutionRequest() { }

	public HDShadowResolutionRequest ShallowCopy() { }

}

