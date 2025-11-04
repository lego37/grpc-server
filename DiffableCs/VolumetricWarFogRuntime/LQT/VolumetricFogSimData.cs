namespace LQT;

public class VolumetricFogSimData
{
	public const int MaxRenderDenMipCount = 7; //Field offset: 0x0
	private RenderTexture[] _denTex; //Field offset: 0x10
	private RenderTexture[] _forceTex; //Field offset: 0x18
	private RenderTexture[] _lBMRhoUTex; //Field offset: 0x20
	private RenderTexture[] _lBMPixyTex; //Field offset: 0x28
	private RenderTexture[] _lBMFlagTex; //Field offset: 0x30
	private RenderTexture _renderTex; //Field offset: 0x38
	private ComputeBuffer _rminBuffer; //Field offset: 0x40
	private ComputeBuffer _enemyRminBuffer; //Field offset: 0x48
	private ComputeBuffer _sdfMinMaxBuffer; //Field offset: 0x50
	private RenderTexture _normalizedSDFTex; //Field offset: 0x58
	private int _currenIndex; //Field offset: 0x60
	[CompilerGenerated]
	private Vector3Int <SimSizes>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private Vector3Int <AlignedSimSizes>k__BackingField; //Field offset: 0x70

	public private Vector3Int AlignedSimSizes
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public RenderTexture CurrDen
	{
		 get { } //Length: 49
	}

	public RenderTexture CurrLBMPixy
	{
		 get { } //Length: 49
	}

	public RenderTexture CurrLBMRhoU
	{
		 get { } //Length: 49
	}

	public ComputeBuffer EnemyRminBuffer
	{
		 get { } //Length: 5
	}

	public RenderTexture Force
	{
		 get { } //Length: 39
	}

	public RenderTexture LBMFlag
	{
		 get { } //Length: 39
	}

	public RenderTexture NormalizedSDFData
	{
		 get { } //Length: 5
	}

	public RenderTexture PrevDen
	{
		 get { } //Length: 43
	}

	public RenderTexture PrevLBMPixy
	{
		 get { } //Length: 43
	}

	public RenderTexture PrevLBMRhoU
	{
		 get { } //Length: 43
	}

	public RenderTexture RenderDen
	{
		 get { } //Length: 5
	}

	public ComputeBuffer RminBuffer
	{
		 get { } //Length: 5
	}

	public ComputeBuffer SDFMinMaxBuffer
	{
		 get { } //Length: 5
	}

	public private Vector3Int SimSizes
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public VolumetricFogSimData() { }

	public void CleanUp() { }

	public void CreateTex(VolumetricFogOfWar fogOfWar) { }

	public void Flip() { }

	[CompilerGenerated]
	public Vector3Int get_AlignedSimSizes() { }

	public RenderTexture get_CurrDen() { }

	public RenderTexture get_CurrLBMPixy() { }

	public RenderTexture get_CurrLBMRhoU() { }

	public ComputeBuffer get_EnemyRminBuffer() { }

	public RenderTexture get_Force() { }

	public RenderTexture get_LBMFlag() { }

	public RenderTexture get_NormalizedSDFData() { }

	public RenderTexture get_PrevDen() { }

	public RenderTexture get_PrevLBMPixy() { }

	public RenderTexture get_PrevLBMRhoU() { }

	public RenderTexture get_RenderDen() { }

	public ComputeBuffer get_RminBuffer() { }

	public ComputeBuffer get_SDFMinMaxBuffer() { }

	[CompilerGenerated]
	public Vector3Int get_SimSizes() { }

	private Vector3Int GetExpandedSimSizes(Vector3Int simSizes) { }

	[CompilerGenerated]
	private void set_AlignedSimSizes(Vector3Int value) { }

	[CompilerGenerated]
	private void set_SimSizes(Vector3Int value) { }

}

