namespace UnityEngine.Rendering.HighDefinition;

internal abstract class IBLFilterBSDF
{
	public struct PlanarTextureFilteringParameters
	{
		public bool smoothPlanarReflection; //Field offset: 0x0
		public RenderTexture captureCameraDepthBuffer; //Field offset: 0x8
		public Matrix4x4 captureCameraIVP; //Field offset: 0x10
		public Matrix4x4 captureCameraVP_NonOblique; //Field offset: 0x50
		public Matrix4x4 captureCameraIVP_NonOblique; //Field offset: 0x90
		public Vector3 captureCameraPosition; //Field offset: 0xD0
		public Vector4 captureCameraScreenSize; //Field offset: 0xDC
		public Vector3 probePosition; //Field offset: 0xEC
		public Vector3 probeNormal; //Field offset: 0xF8
		public float captureFOV; //Field offset: 0x104
		public float captureNearPlane; //Field offset: 0x108
		public float captureFarPlane; //Field offset: 0x10C

	}

	protected Material m_convolveMaterial; //Field offset: 0x10
	protected Matrix4x4[] m_faceWorldToViewMatrixMatrices; //Field offset: 0x18
	protected HDRenderPipelineRuntimeResources m_RenderPipelineResources; //Field offset: 0x20
	protected MipGenerator m_MipGenerator; //Field offset: 0x28

	protected IBLFilterBSDF() { }

	public abstract void Cleanup() { }

	public abstract void FilterCubemap(CommandBuffer cmd, Texture source, RenderTexture target) { }

	public abstract void FilterCubemapMIS(CommandBuffer cmd, Texture source, RenderTexture target, RenderTexture conditionalCdf, RenderTexture marginalRowCdf) { }

	public abstract void FilterPlanarTexture(CommandBuffer cmd, RenderTexture source, ref PlanarTextureFilteringParameters planarTextureFilteringParameters, RenderTexture target) { }

	public abstract void Initialize(CommandBuffer cmd) { }

	public abstract bool IsInitialized() { }

}

