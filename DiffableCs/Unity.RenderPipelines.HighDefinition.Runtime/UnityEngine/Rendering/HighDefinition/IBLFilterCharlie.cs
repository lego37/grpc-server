namespace UnityEngine.Rendering.HighDefinition;

internal class IBLFilterCharlie : IBLFilterBSDF
{

	public IBLFilterCharlie(HDRenderPipelineRuntimeResources renderPipelineResources, MipGenerator mipGenerator) { }

	public virtual void Cleanup() { }

	public virtual void FilterCubemap(CommandBuffer cmd, Texture source, RenderTexture target) { }

	private void FilterCubemapCommon(CommandBuffer cmd, Texture source, RenderTexture target, Matrix4x4[] worldToViewMatrices) { }

	public virtual void FilterCubemapMIS(CommandBuffer cmd, Texture source, RenderTexture target, RenderTexture conditionalCdf, RenderTexture marginalRowCdf) { }

	public virtual void FilterPlanarTexture(CommandBuffer cmd, RenderTexture source, ref PlanarTextureFilteringParameters planarTextureFilteringParameters, RenderTexture target) { }

	public virtual void Initialize(CommandBuffer cmd) { }

	public virtual bool IsInitialized() { }

}

