namespace UnityEngine.Rendering.HighDefinition;

public class AOVRequestBuilder : IDisposable
{
	private List<AOVRequestData> m_AOVRequestDataData; //Field offset: 0x10

	public AOVRequestBuilder() { }

	public AOVRequestBuilder Add(AOVRequest settings, AOVRequestBufferAllocator bufferAllocator, List<GameObject> includedLightList, AOVBuffers[] aovBuffers, FramePassCallback callback) { }

	public AOVRequestBuilder Add(AOVRequest settings, AOVRequestBufferAllocator bufferAllocator, List<GameObject> includedLightList, AOVBuffers[] aovBuffers, CustomPassAOVBuffers[] customPassAovBuffers, AOVRequestCustomPassBufferAllocator customPassbufferAllocator, FramePassCallbackEx callback) { }

	public AOVRequestDataCollection Build() { }

	public override void Dispose() { }

}

