namespace Uncapped;

public class UiBloomParameters
{
	public GraphicsFormat Format; //Field offset: 0x10
	public ComputeShader Prefilter; //Field offset: 0x18
	public ComputeShader DownSample; //Field offset: 0x20
	public ComputeShader UpSample; //Field offset: 0x28
	public Material Composition; //Field offset: 0x30
	[Range(1, 8)]
	public int Iterations; //Field offset: 0x38
	[Range(0, 10)]
	public float Threshold; //Field offset: 0x3C
	[Range(0, 1)]
	public float Scatter; //Field offset: 0x40

	public UiBloomParameters() { }

}

