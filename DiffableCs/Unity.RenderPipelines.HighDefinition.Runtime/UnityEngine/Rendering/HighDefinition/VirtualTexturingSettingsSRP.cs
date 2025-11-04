namespace UnityEngine.Rendering.HighDefinition;

internal sealed class VirtualTexturingSettingsSRP
{
	public int streamingCpuCacheSizeInMegaBytes; //Field offset: 0x10
	public int streamingMipPreloadTexturesPerFrame; //Field offset: 0x14
	public int streamingPreloadMipCount; //Field offset: 0x18
	public List<GPUCacheSettingSRP> streamingGpuCacheSettings; //Field offset: 0x20

	public VirtualTexturingSettingsSRP() { }

}

