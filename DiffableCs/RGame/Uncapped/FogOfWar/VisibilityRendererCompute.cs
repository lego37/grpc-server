namespace Uncapped.FogOfWar;

public class VisibilityRendererCompute
{
	private static readonly int MaskTextureId; //Field offset: 0x0
	private const int MaxFoWUnitCount = 2000; //Field offset: 0x0
	private const float ThreadGroupDimention = 8; //Field offset: 0x0
	private static readonly int UnitCountId; //Field offset: 0x4
	private static readonly int UnitVisionRangeBufferId; //Field offset: 0x8
	private static readonly int TextureSizeId; //Field offset: 0xC
	private MapInfo _map; //Field offset: 0x10
	private RenderTexture _maskTexture; //Field offset: 0x30
	private ComputeShader _visibilityShader; //Field offset: 0x38
	private Vector3[] _unitVisionRanges; //Field offset: 0x40
	private int _unitCount; //Field offset: 0x48
	private ComputeBuffer _unitVisionRangeBuffer; //Field offset: 0x50
	private byte _clearValue; //Field offset: 0x58
	private Color _clearColor; //Field offset: 0x5C
	private Vector4 _textureSize; //Field offset: 0x6C
	private float _mapSizeNormalizer; //Field offset: 0x7C
	private float _resolutionNormalizer; //Field offset: 0x80

	private static VisibilityRendererCompute() { }

	public VisibilityRendererCompute(ComputeShader visibilityShader) { }

	public void ClearUnits() { }

	public RenderTexture Draw() { }

	public void FireGpuCompute() { }

	public void Init(MapInfo map) { }

	public void OnDestroy() { }

	public void QueueUnit(Vector3 worldPosition, float radius) { }

}

