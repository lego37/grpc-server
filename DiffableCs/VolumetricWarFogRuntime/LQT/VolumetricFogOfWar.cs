namespace LQT;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class VolumetricFogOfWar : MonoBehaviour
{
	public static class ShaderConstants
	{
		public static readonly int ScatteringIntensity; //Field offset: 0x0
		public static readonly int RenderSizes; //Field offset: 0x4
		public static readonly int SimSizes; //Field offset: 0x8
		public static readonly int SimSizesInv; //Field offset: 0xC
		public static readonly int UVWToWorldMatrix; //Field offset: 0x10
		public static readonly int SkySH; //Field offset: 0x14
		public static readonly int VolumeTexture; //Field offset: 0x18
		public static readonly int AlignedSimSizes; //Field offset: 0x1C
		public static readonly int StepSizeMultiplier; //Field offset: 0x20
		public static readonly int WorldToVolume; //Field offset: 0x24
		public static readonly int StepCountLimit; //Field offset: 0x28
		public static readonly int VolumeToWorld; //Field offset: 0x2C
		public static readonly int PushStrength; //Field offset: 0x30
		public static readonly int TwistStrength; //Field offset: 0x34
		public static readonly int RepelStrength; //Field offset: 0x38
		public static readonly int SurroundingStrength; //Field offset: 0x3C
		public static readonly int SurroundingDirectionDegree; //Field offset: 0x40
		public static readonly int ConfineStrength; //Field offset: 0x44
		public static readonly int SmokeGradStrength; //Field offset: 0x48
		public static readonly int EnemyStrength; //Field offset: 0x4C
		public static readonly int ExtendScale; //Field offset: 0x50
		public static readonly int SmoothScale; //Field offset: 0x54
		public static readonly int Dt; //Field offset: 0x58
		public static readonly int DomainShrinkOuterX; //Field offset: 0x5C
		public static readonly int DomainShrinkOuterZ; //Field offset: 0x60
		public static readonly int DomainShrinkInnerXHi; //Field offset: 0x64
		public static readonly int DomainShrinkInnerXLo; //Field offset: 0x68
		public static readonly int SimDenOffset; //Field offset: 0x6C
		public static readonly int NumUnits; //Field offset: 0x70
		public static readonly int EnemyNumUnits; //Field offset: 0x74
		public static readonly int Radius; //Field offset: 0x78
		public static readonly int EnemyRadius; //Field offset: 0x7C
		public static readonly int SRVFriendlyUnitsDataBuffer; //Field offset: 0x80
		public static readonly int SRVEnemyUnitsDataBuffer; //Field offset: 0x84
		public static readonly int SRVInitDenTex; //Field offset: 0x88
		public static readonly int SRVSimDen; //Field offset: 0x8C
		public static readonly int UAVSimDen; //Field offset: 0x90
		public static readonly int UAVSimDen2; //Field offset: 0x94
		public static readonly int UAVRenderDen; //Field offset: 0x98
		public static readonly int UAVRenderDenDiv2; //Field offset: 0x9C
		public static readonly int UAVRenderDenDiv4; //Field offset: 0xA0
		public static readonly int MipGenTexSize; //Field offset: 0xA4
		public static readonly int SRVLBMFlag; //Field offset: 0xA8
		public static readonly int UAVLBMFlag; //Field offset: 0xAC
		public static readonly int SRVForce; //Field offset: 0xB0
		public static readonly int UAVForce; //Field offset: 0xB4
		public static readonly int SRVLBMRhoU; //Field offset: 0xB8
		public static readonly int UAVLBMRhoU; //Field offset: 0xBC
		public static readonly int UAVLBMRhoU2; //Field offset: 0xC0
		public static readonly int SRVLBMPixy; //Field offset: 0xC4
		public static readonly int UAVLBMPixy; //Field offset: 0xC8
		public static readonly int UAVLBMPixy2; //Field offset: 0xCC
		public static readonly int SRVRminBuffer; //Field offset: 0xD0
		public static readonly int UAVRminBuffer; //Field offset: 0xD4
		public static readonly int SRVEnemyRminBuffer; //Field offset: 0xD8
		public static readonly int UAVEnemyRminBuffer; //Field offset: 0xDC
		public static readonly int SRVSDFData; //Field offset: 0xE0
		public static readonly int SDFSizes; //Field offset: 0xE4
		public static readonly int SRVSDFMinMax; //Field offset: 0xE8
		public static readonly int UAVSDFMinMax; //Field offset: 0xEC
		public static readonly int UAVNormalizedSDFData; //Field offset: 0xF0

		private static ShaderConstants() { }

	}

	public const int MaxEnemyFoWUnitCount = 602; //Field offset: 0x0
	public const int MaxFriendlyFoWUnitCount = 1204; //Field offset: 0x0
	public VolumetricFogOfWarParameters Parameters; //Field offset: 0x20
	public VolumetricFogOfWarParameters ParametersPresetHigh; //Field offset: 0x28
	public VolumetricFogOfWarParameters ParametersPresetLow; //Field offset: 0x30
	private VolumetricWarFogRenderer _renderer; //Field offset: 0x38
	private VolumetricWarFogSimulation _simulation; //Field offset: 0x40
	private CustomPassVolume _raymCustomVolume; //Field offset: 0x48
	private VolumetricFogOfWarCustomPass _raymCustomPass; //Field offset: 0x50
	private bool _enableDebugMaterial; //Field offset: 0x58
	[HideInInspector]
	public int FriendlyUnitCount; //Field offset: 0x5C
	[HideInInspector]
	public FriendlyUnitFogData[] FriendlyUnitData; //Field offset: 0x60
	[HideInInspector]
	public int EnemyUnitCount; //Field offset: 0x68
	[HideInInspector]
	public EnemyUnitFogData[] EnemyUnitData; //Field offset: 0x70

	public VolumetricFogOfWar() { }

	private void ApplyHighParameters() { }

	private void ApplyLowParameters() { }

	private void BeginContextRendering(ScriptableRenderContext src, List<Camera> cameras) { }

	protected void LateUpdate() { }

	protected void OnDisable() { }

	protected void OnDrawGizmosSelected() { }

	protected void OnEnable() { }

	protected void OnValidate() { }

	private void RunSimulation(ScriptableRenderContext src) { }

}

