namespace UnityEngine.Rendering.HighDefinition;

internal class WaterSimulationResources
{
	private float m_Time; //Field offset: 0x10
	public float simulationTime; //Field offset: 0x14
	public float deltaTime; //Field offset: 0x18
	public int simulationResolution; //Field offset: 0x1C
	public int maxNumBands; //Field offset: 0x20
	public WaterSurfaceType surfaceType; //Field offset: 0x24
	public WaterSpectrumParameters spectrum; //Field offset: 0x28
	public WaterRenderingParameters rendering; //Field offset: 0x6C
	public WaterSimulationResourcesGPU gpuBuffers; //Field offset: 0xD0
	public WaterSimulationResourcesCPU cpuBuffers; //Field offset: 0xD8

	public WaterSimulationResources() { }

	public bool AllocatedTextures() { }

	public void AllocateSimulationBuffersCPU() { }

	public void AllocateSimulationBuffersGPU() { }

	public void CheckCausticsResources(bool used, int causticsResolution) { }

	public void InitializeSimulationResources(int simulationRes, int nbBands) { }

	public void ReleaseSimulationBuffersCPU() { }

	public void ReleaseSimulationBuffersGPU() { }

	public void ReleaseSimulationResources() { }

	public void Update(float timeMultiplier) { }

	public bool ValidResources(int simulationRes, int nbBands) { }

}

