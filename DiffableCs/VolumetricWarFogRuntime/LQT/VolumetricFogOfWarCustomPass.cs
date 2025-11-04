namespace LQT;

internal class VolumetricFogOfWarCustomPass : CustomPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Material, SGParam> <>9__58_0; //Field offset: 0x8
		public static Action<Material, SGParam> <>9__58_1; //Field offset: 0x10
		public static Action<Material, SGParam> <>9__58_2; //Field offset: 0x18
		public static Action<Material, SGParam> <>9__58_3; //Field offset: 0x20
		public static Action<Material, SGParam> <>9__58_4; //Field offset: 0x28
		public static Action<CommandBuffer, ComputeShader, Int32, SGParam> <>9__58_5; //Field offset: 0x30
		public static Action<CommandBuffer, ComputeShader, Int32, SGParam> <>9__58_6; //Field offset: 0x38
		public static Action<CommandBuffer, ComputeShader, Int32, SGParam> <>9__58_7; //Field offset: 0x40
		public static Action<CommandBuffer, ComputeShader, Int32, SGParam> <>9__58_8; //Field offset: 0x48
		public static Action<CommandBuffer, ComputeShader, Int32, SGParam> <>9__58_9; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal void <InitShaderGraphParam>b__58_0(Material material, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_1(Material material, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_2(Material material, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_3(Material material, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_4(Material material, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_5(CommandBuffer cmd, ComputeShader cs, int kernel, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_6(CommandBuffer cmd, ComputeShader cs, int _, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_7(CommandBuffer cmd, ComputeShader cs, int _, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_8(CommandBuffer cmd, ComputeShader cs, int _, SGParam p) { }

		internal void <InitShaderGraphParam>b__58_9(CommandBuffer cmd, ComputeShader cs, int _, SGParam p) { }

	}

	public class SGParam
	{
		public int NameId; //Field offset: 0x10
		public string Name; //Field offset: 0x18
		public SGParamType Type; //Field offset: 0x20
		public Texture T; //Field offset: 0x28
		public Vector4 V; //Field offset: 0x30

		public SGParam() { }

	}

	public enum SGParamType
	{
		Texture = 0,
		Float = 1,
		Vector2 = 2,
		Vector3 = 3,
		Color = 4,
		Max = 5,
	}

	public static class ShaderConstants
	{
		public static readonly int ViewportSize; //Field offset: 0x0
		public static readonly int DepthBufferSize; //Field offset: 0x4
		public static readonly int PixelCount; //Field offset: 0x8
		public static readonly int CheckerBoardIdx; //Field offset: 0xC
		public static readonly int TransmitUAV; //Field offset: 0x10
		public static readonly int TransmitInput; //Field offset: 0x14
		public static readonly int InputTex; //Field offset: 0x18
		public static readonly int HalfScreenSize; //Field offset: 0x1C
		public static readonly int QuarterResBufSize; //Field offset: 0x20
		public static readonly int LowResolutionTexture; //Field offset: 0x24
		public static readonly int OutputUpscaledTexture; //Field offset: 0x28
		public static readonly int ShaderVariablesBilateralUpsample; //Field offset: 0x2C

		private static ShaderConstants() { }

	}

	private static ProfilingSampler RayMarchingProfiler; //Field offset: 0x0
	private VolumetricWarFogRenderer _renderer; //Field offset: 0x90
	private VolumetricFogSimData _simData; //Field offset: 0x98
	private RTHandle _fogTransmitLo; //Field offset: 0xA0
	private RTHandle _rayMarchingLoTmp; //Field offset: 0xA8
	private RTHandle _fogTransmitHi; //Field offset: 0xB0
	private RTHandle _rayMarchingOutput; //Field offset: 0xB8
	private RTHandle _checkerBoardUpSampleOutput; //Field offset: 0xC0
	private RTHandle _halfResBlurInput; //Field offset: 0xC8
	private RTHandle _halfResBlurOutput; //Field offset: 0xD0
	private RTHandle _halfResUpSampleInput; //Field offset: 0xD8
	private RTHandle _fullSceenPassInput; //Field offset: 0xE0
	private int _checkerBoardIdx; //Field offset: 0xE8
	private bool _canUseCheckerBoard; //Field offset: 0xEC
	private int _checkerBoardCount; //Field offset: 0xF0
	private int _lastFrameCount; //Field offset: 0xF4
	private Vector2Int _halfResBufferSize; //Field offset: 0xF8
	private bool _stateChanged; //Field offset: 0x100
	private ComputeShader _rayMarchingShader; //Field offset: 0x108
	private ComputeShader _upSampleShader; //Field offset: 0x110
	private Material _fullScreenMat; //Field offset: 0x118
	private bool _isActive; //Field offset: 0x120
	private bool _useComputeShader; //Field offset: 0x121
	private bool _halfResRayMarching; //Field offset: 0x122
	private bool _checkerBoardRender; //Field offset: 0x123
	private bool _gaussianBlur; //Field offset: 0x124
	private bool _debugQuarterRes; //Field offset: 0x125
	private Vector3 _prevCameraPos; //Field offset: 0x128
	private MaterialPropertyBlock _fullSceenMPB; //Field offset: 0x138
	private List<SGParam> _sgParams; //Field offset: 0x140
	internal Action<Material, SGParam>[] _getActions; //Field offset: 0x148
	internal Action<CommandBuffer, ComputeShader, Int32, SGParam>[] _setActions; //Field offset: 0x150
	private int _krnlRayMarching; //Field offset: 0x158
	private int _krnlRayMarchingHalfRes; //Field offset: 0x15C
	private int _krnlRayMarchingCheckerBoardFull; //Field offset: 0x160
	private int _krnlRayMarchingCheckerBoardHalf; //Field offset: 0x164
	private int _krnlRayMarchingCheckerBoardFullUpSample; //Field offset: 0x168
	private int _krnlRayMarchingCheckerBoardHalfUpSample; //Field offset: 0x16C
	private int _krnlRayMarchingCheckerBoardHalfResUpSample; //Field offset: 0x170
	private int _krnlRayMarchingCheckerBoardFullResUpSample; //Field offset: 0x174
	private int _krnlRayMarchingCheckerBoardBlur4; //Field offset: 0x178
	private int _krnlRayMarchingCheckerBoardBlur8; //Field offset: 0x17C
	private int _krnlUpSample; //Field offset: 0x180

	public bool IsActive
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	private static VolumetricFogOfWarCustomPass() { }

	public VolumetricFogOfWarCustomPass() { }

	public void BilateralUpSample(CommandBuffer cmd, int viewSizeX, int viewSizeY, Vector2Int cameraDepthSize, bool useCheckerBoardUpSample) { }

	protected bool CanRenderWithCheckerBoard(CustomPassContext ctx, int halfBufferSizeX, int halfBufferSizeY) { }

	protected virtual void Cleanup() { }

	private static int DivRoundUp(int x, int y) { }

	protected virtual void Execute(CustomPassContext ctx) { }

	private int FindKernel(ComputeShader cs, string kernelName) { }

	public bool get_IsActive() { }

	public void GetMaterialParameter(in VolumetricFogOfWarParameters parameters) { }

	public void Init(ComputeShader rayMarchingcs, ComputeShader upSamplecs, Material fullScreenMat, VolumetricWarFogRenderer renderer, VolumetricFogSimData simData) { }

	private void InitSGParam(string paramName, SGParamType type) { }

	public void InitShaderGraphParam() { }

	public void set_IsActive(bool value) { }

	protected virtual void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

	private void SetupTexture() { }

	private void ToggleRenderFeature(ref bool feature, bool enabled) { }

}

