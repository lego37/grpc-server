namespace LQT;

[CreateAssetMenu(fileName = "VolumatricFogOfWarParameters", menuName = "Scriptable Objects/Volumatric Fog Of War Parameters", order = 1)]
public class VolumetricFogOfWarParameters : ScriptableObject
{
	[Header("Rendering")]
	[Space]
	public ComputeShader RayMarchingShader; //Field offset: 0x18
	public ComputeShader UpSampleShader; //Field offset: 0x20
	public Material RayMarchingFullScreenPassMat; //Field offset: 0x28
	public Vector3 RenderSizes; //Field offset: 0x30
	public Material Mat; //Field offset: 0x40
	public float ScatteringIntensity; //Field offset: 0x48
	public float StepSizeMultiplier; //Field offset: 0x4C
	[Tooltip("The max ray marching steps.")]
	public uint StepCountLimit; //Field offset: 0x50
	[Tooltip("Whether to compute shader for cloud raymarching, it will support features like half res, checkerboard and gaussian blur")]
	public bool UseComputeForVolumetricRendering; //Field offset: 0x54
	[Tooltip("Additional blur pass to remove noise and banding artifacts")]
	public bool UseGaussianBlur; //Field offset: 0x55
	[Tooltip("Whether to compute ray marching in half resolution texture")]
	public bool UseHalfResRayMarching; //Field offset: 0x56
	[Tooltip("Whether to use checker board rendering which will only update 1 pixel out of 2x2 pixels in the half res buffer in checker border pattern")]
	public bool UseCheckerBoardRender; //Field offset: 0x57
	[Tooltip("For Debugging, force render at quarter res")]
	public bool DebugQuarterRes; //Field offset: 0x58
	[Header("Debug")]
	[Space]
	[Tooltip("For Debugging, the debug material")]
	public Material DebugMaterial; //Field offset: 0x60
	[Tooltip("For Debugging, use the DebugMaterial as fog of war material")]
	public bool EnableDebugMaterial; //Field offset: 0x68
	[Header("Simulation")]
	[Space]
	public ComputeShader FogSimShader; //Field offset: 0x70
	[Tooltip("The size of the simulation domain, the aspect ratio of the size x and z is locked to the same ratio as the RenderSizes")]
	public Vector3Int SimulationSizes; //Field offset: 0x78
	public Texture3D InitDenTex3D; //Field offset: 0x88
	public Texture3D SDFData3D; //Field offset: 0x90
	public int NumInterator; //Field offset: 0x98
	[Range(-50, 50)]
	public float PushStrength; //Field offset: 0x9C
	[Range(-20, 20)]
	public float TwistStrength; //Field offset: 0xA0
	[Range(-50, 50)]
	public float RepelStrength; //Field offset: 0xA4
	[Range(0, 100)]
	public float ConfineStrength; //Field offset: 0xA8
	[Range(0, 10)]
	public float SurroundingStrength; //Field offset: 0xAC
	[Range(0, 360)]
	public float SurroundingDirectionDegree; //Field offset: 0xB0
	[Range(0, 1)]
	public float SmokeGradStrength; //Field offset: 0xB4
	[Range(0, 1)]
	[Tooltip("Use to scale the smooth range around the inner layer.")]
	public float SmoothScale; //Field offset: 0xB8
	[Range(2, 100)]
	public float CommonUnitRadius; //Field offset: 0xBC
	[Range(1, 5)]
	public float UnitExtendScale; //Field offset: 0xC0
	[Range(2, 100)]
	public float EnemyUnitRadius; //Field offset: 0xC4
	[Range(-50, 50)]
	public float EnemyStrength; //Field offset: 0xC8
	[Range(0, 50)]
	[Tooltip("The simulated fog x boundary used to align with unit moving boundary.")]
	public int DomainShrinkOuterX; //Field offset: 0xCC
	[Range(0, 50)]
	[Tooltip("The simulated fog z boundary used to align with unit moving boundary.")]
	public int DomainShrinkOuterZ; //Field offset: 0xD0
	[Range(0, 50)]
	[Tooltip("The outer simulated fog boundary along the domain.")]
	public int DomainShrinkInnerXHi; //Field offset: 0xD4
	[Range(0, 50)]
	[Tooltip("The inner simulated fog boundary along the domain.")]
	public int DomainShrinkInnerXLo; //Field offset: 0xD8
	[Tooltip("Switch between D3Q19 and D3Q27.")]
	public bool UseD3Q19; //Field offset: 0xDC
	[Tooltip("Enable force reaction when enemy entries the range.")]
	public bool EnableEnemyForce; //Field offset: 0xDD
	private Vector3Int _historySimSizes; //Field offset: 0xE0
	private Vector3 _historyRenderSizes; //Field offset: 0xEC
	private bool _simSizeChanged; //Field offset: 0xF8

	public Material RenderMat
	{
		 get { } //Length: 232
	}

	public bool SimSizeChanged
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public bool UseComputeShader
	{
		 get { } //Length: 17
	}

	public VolumetricFogOfWarParameters() { }

	public Material get_RenderMat() { }

	public bool get_SimSizeChanged() { }

	public bool get_UseComputeShader() { }

	[ExecuteInEditMode]
	protected void OnValidate() { }

	public void set_SimSizeChanged(bool value) { }

}

