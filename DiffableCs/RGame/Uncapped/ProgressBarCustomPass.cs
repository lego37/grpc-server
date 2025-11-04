namespace Uncapped;

public class ProgressBarCustomPass : CustomPass
{
	internal struct RenderData
	{
		public float3 Position; //Field offset: 0x0
		public float Percent; //Field offset: 0xC
		public float4 Color; //Field offset: 0x10
		public float2 HalfSize; //Field offset: 0x20
		public float2 Pad; //Field offset: 0x28

	}

	[SerializeField]
	private Material _progressBarMaterial; //Field offset: 0x90
	[SerializeField]
	[Tooltip("Optional material - can exclude if rendering order doesn't matter (ex. no progress bar overlaps) for some savings")]
	private Material _progressBarMaterialDepthPass; //Field offset: 0x98
	private ComputeBuffer _progressBarVertexBuffer; //Field offset: 0xA0
	private int _numQuads; //Field offset: 0xA8
	private int _maxSize; //Field offset: 0xAC

	public ProgressBarCustomPass() { }

	protected virtual void Cleanup() { }

	protected virtual void Execute(CustomPassContext ctx) { }

	public void SetData(RenderData[] points, int progressBarCount) { }

	public void SetMaxSize(int maxSize) { }

	protected virtual void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

}

