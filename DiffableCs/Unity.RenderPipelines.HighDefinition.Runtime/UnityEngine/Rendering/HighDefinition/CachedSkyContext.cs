namespace UnityEngine.Rendering.HighDefinition;

internal struct CachedSkyContext
{
	public Type type; //Field offset: 0x0
	public SkyRenderingContext renderingContext; //Field offset: 0x8
	public int hash; //Field offset: 0x10
	public int refCount; //Field offset: 0x14

	public void Cleanup() { }

	public void Reset() { }

}

