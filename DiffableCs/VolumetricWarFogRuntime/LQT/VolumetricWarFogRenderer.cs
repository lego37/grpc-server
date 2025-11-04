namespace LQT;

internal class VolumetricWarFogRenderer
{
	private static Mesh FlipNormalMesh; //Field offset: 0x0
	private VolumetricFogOfWar _fogOfWar; //Field offset: 0x10
	private Vector4[] _skySH; //Field offset: 0x18
	private MeshRenderer _volumetricFogRenderer; //Field offset: 0x20
	private Transform _root; //Field offset: 0x28

	public VolumetricWarFogRenderer(VolumetricFogOfWar warFog) { }

	private Mesh CreateFlipNormalCubeMesh() { }

	public void DeInit() { }

	public bool Init() { }

	public void SetVisible(bool visible) { }

	public void UpdateComputeShaderParameters(VolumetricFogSimData simData, CommandBuffer cmd, ComputeShader cs, int kernel) { }

	public void UpdateMaterialParameters(VolumetricFogSimData simData) { }

	public void UpdateRenderer() { }

	private void UpdateSkySHCoefficients() { }

}

