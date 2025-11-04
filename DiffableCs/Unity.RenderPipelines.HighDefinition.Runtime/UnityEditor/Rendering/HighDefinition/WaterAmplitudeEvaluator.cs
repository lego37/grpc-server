namespace UnityEditor.Rendering.HighDefinition;

internal class WaterAmplitudeEvaluator
{
	[BurstCompile]
	public struct ReductionStep : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float4> InputBuffer; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float4> OutputBuffer; //Field offset: 0x10

		public override void Execute(int index) { }

	}

	private const int k_NumIterations = 32; //Field offset: 0x0
	private const int k_NumTimeSteps = 512; //Field offset: 0x0
	private const WaterSimulationResolution resolutionEnum = 64; //Field offset: 0x0
	private const int resolution = 64; //Field offset: 0x0
	private const int numPixels = 4096; //Field offset: 0x0

	public WaterAmplitudeEvaluator() { }

	private static void EvaluateMaxAmplitude(NativeArray<float4> startBuffer, NativeArray<float4> intBuffer, NativeArray<float4> finBuffer) { }

}

