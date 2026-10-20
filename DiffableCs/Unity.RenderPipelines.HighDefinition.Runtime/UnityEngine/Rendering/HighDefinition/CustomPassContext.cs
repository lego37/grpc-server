namespace UnityEngine.Rendering.HighDefinition;

public struct CustomPassContext
{
	public readonly ScriptableRenderContext renderContext; //Field offset: 0x0
	public readonly CommandBuffer cmd; //Field offset: 0x8
	public readonly HDCamera hdCamera; //Field offset: 0x10
	public CullingResults cullingResults; //Field offset: 0x18
	public readonly CullingResults cameraCullingResults; //Field offset: 0x28
	public readonly RTHandle cameraColorBuffer; //Field offset: 0x38
	public readonly RTHandle cameraDepthBuffer; //Field offset: 0x40
	public readonly RTHandle cameraNormalBuffer; //Field offset: 0x48
	public readonly RTHandle cameraMotionVectorsBuffer; //Field offset: 0x50
	public readonly Lazy<RTHandle> customColorBuffer; //Field offset: 0x58
	public readonly Lazy<RTHandle> customDepthBuffer; //Field offset: 0x60
	public readonly MaterialPropertyBlock propertyBlock; //Field offset: 0x68
	internal readonly CustomPassInjectionPoint injectionPoint; //Field offset: 0x70

	internal CustomPassContext(ScriptableRenderContext renderContext, CommandBuffer cmd, HDCamera hdCamera, CullingResults cullingResults, CullingResults cameraCullingResults, RTHandle cameraColorBuffer, RTHandle cameraDepthBuffer, RTHandle cameraNormalBuffer, RTHandle cameraMotionVectorsBuffer, Lazy<RTHandle> customColorBuffer, Lazy<RTHandle> customDepthBuffer, MaterialPropertyBlock propertyBlock, CustomPassInjectionPoint injectionPoint) { }

}

