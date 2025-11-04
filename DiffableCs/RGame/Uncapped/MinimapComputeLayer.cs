namespace Uncapped;

public class MinimapComputeLayer
{
	private struct GpuFootprint
	{
		public Vector4 SquarePayload; //Field offset: 0x0
		public Vector4 Color; //Field offset: 0x10

	}

	private const int MaxMinimapLayerUnitCount = 2000; //Field offset: 0x0
	private const float ThreadGroupDimention = 8; //Field offset: 0x0
	private static readonly int MinimapLayerResultTextureId; //Field offset: 0x0
	private static readonly int UnitCountId; //Field offset: 0x4
	private static readonly int UnitFootprintBufferId; //Field offset: 0x8
	private RenderTexture _minimapTexture; //Field offset: 0x10
	private ComputeShader _minimapShader; //Field offset: 0x18
	private Color _clearColor; //Field offset: 0x20
	private ComputeBuffer _unitFootprintBuffer; //Field offset: 0x30
	private int _unitCount; //Field offset: 0x38
	private GpuFootprint[] _unitMinimapGpuFootprints; //Field offset: 0x40
	private RawImage _outputImage; //Field offset: 0x48
	private MinimapInfo _minimapInfo; //Field offset: 0x50

	private static MinimapComputeLayer() { }

	public MinimapComputeLayer(ComputeShader minimapShader, RawImage outputImage) { }

	public void Clear() { }

	public void Draw() { }

	private void FireGpuCompute() { }

	public void OnDestroy() { }

	public void PushDrawItem(float iconSize, Vector2 minimapLocation, Color color) { }

	private void SetupGraphicsResources() { }

	public void SetupMap(MinimapInfo map) { }

}

