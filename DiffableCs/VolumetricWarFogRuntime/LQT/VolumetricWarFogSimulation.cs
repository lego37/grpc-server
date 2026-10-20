namespace LQT;

internal class VolumetricWarFogSimulation
{
	public enum SimProfileId
	{
		Init = 0,
		UpdateForceAndConfine = 1,
		SimLBMD3Q19 = 2,
		SimLBMD3Q27 = 3,
		UpdateRmin = 4,
		UpdateEnemyRmin = 5,
		UpdateFog = 6,
		AdvectDen = 7,
		MipGenDen = 8,
		MaxId = 9,
	}

	private static ProfilingSampler[] SimulationSampler; //Field offset: 0x0
	private VolumetricFogOfWar _fogOfWar; //Field offset: 0x10
	private ComputeShader _simShader; //Field offset: 0x18
	private int _krnlInitDen; //Field offset: 0x20
	private int _krnlAdvectDen; //Field offset: 0x24
	private int _krnlMipGenDen; //Field offset: 0x28
	private int _krnlInitLBM; //Field offset: 0x2C
	private int _krnlInitRminBuffer; //Field offset: 0x30
	private int _krnlSimLBMD3Q19; //Field offset: 0x34
	private int _krnlSimLBMD3Q27; //Field offset: 0x38
	private int _krnlUpdateForceAndConfine; //Field offset: 0x3C
	private int _krnlUpdateRminS; //Field offset: 0x40
	private int _krnlUpdateEnemyRminS; //Field offset: 0x44
	private int _krnlUpdateFog; //Field offset: 0x48
	private int _krnlFindSDFMinMax; //Field offset: 0x4C
	private int _krnlNormalizeSDF; //Field offset: 0x50
	private VolumetricFogSimData _simData; //Field offset: 0x58
	private bool _firstRun; //Field offset: 0x60
	private ComputeBuffer _friendlyUnitsBuffer; //Field offset: 0x68
	private ComputeBuffer _enemyUnitsBuffer; //Field offset: 0x70
	private int _iter; //Field offset: 0x78

	public VolumetricFogSimData SimData
	{
		 get { } //Length: 5
	}

	private static VolumetricWarFogSimulation() { }

	public VolumetricWarFogSimulation(VolumetricFogOfWar warFog) { }

	public void DeInit() { }

	private static int DivRoundUp(int x, int y) { }

	public void DoSimulation(CommandBuffer cmd, float dt, int unitCount, FriendlyUnitFogData[] friendlyUnitData, int enemyUnitCount, EnemyUnitFogData[] enemyUnitData) { }

	public VolumetricFogSimData get_SimData() { }

	public static ProfilingSampler GetProfileSampler(SimProfileId simId) { }

	public bool Init(ComputeShader simShader, int maxFriendlyFoWCount, int maxEnemyFoWCount) { }

}

