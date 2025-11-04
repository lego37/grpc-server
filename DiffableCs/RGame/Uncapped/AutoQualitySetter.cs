namespace Uncapped;

public class AutoQualitySetter : MonoBehaviour
{
	private const int MinimumRamSize = 8192; //Field offset: 0x0
	private const float MidQualityThreshold = 0,3; //Field offset: 0x0
	private const float HighQualityThreshold = 0,6; //Field offset: 0x0
	private const int IntelGpuMidThreshold = 60000; //Field offset: 0x0
	private const int IntelGpuHighThreshold = 106004; //Field offset: 0x0
	private const int AmdGpuMidThreshold = 60000; //Field offset: 0x0
	private const int NvidiaGpuMidThreshold = 60000; //Field offset: 0x0
	private const int AmdGpuHighThreshold = 106004; //Field offset: 0x0
	private const int KnownNvidiaGenerationGate = 10488; //Field offset: 0x0
	private const int NvidiaTuringGenerationGate = 8096; //Field offset: 0x0
	private const int ProcessorCoreCountTarget = 4; //Field offset: 0x0
	private const int ProcessorFrequencyTarget = 3500; //Field offset: 0x0
	private const int RecommendedRamSize = 16384; //Field offset: 0x0
	private const int NvidiaGpuHighThreshold = 106004; //Field offset: 0x0
	[SerializeField]
	private GpuScoreTable _nvidiaScoreTable; //Field offset: 0x20
	[SerializeField]
	private GpuScoreTable _amdScoreTable; //Field offset: 0x28
	[SerializeField]
	private GpuScoreTable _intelScoreTable; //Field offset: 0x30

	public AutoQualitySetter() { }

	public GraphicsPreset AutoSetQuality() { }

	private float ComputeCpuScore(int coreCount, int frequency) { }

	private float ComputeRamScore(int ramSize) { }

	private float LookupGpuScore(int vendorID, int deviceID) { }

	private GraphicsPreset PickQuality(float totalSystemScore) { }

}

