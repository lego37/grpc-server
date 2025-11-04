namespace UnityEngine.Rendering.HighDefinition;

internal class WaterCPUSimulation
{
	[BurstCompile]
	public struct EvaluateDispersion : IJobParallelFor
	{
		public int simulationResolution; //Field offset: 0x0
		public int bufferOffset; //Field offset: 0x4
		public float patchSize; //Field offset: 0x8
		public float simulationTime; //Field offset: 0xC
		[ReadOnly]
		public NativeArray<float2> H0Buffer; //Field offset: 0x10
		[WriteOnly]
		public NativeArray<float4> HtRealBuffer; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<float4> HtImaginaryBuffer; //Field offset: 0x30

		public override void Execute(int index) { }

	}

	[BurstCompile]
	public struct InverseFFT : IJobParallelFor
	{
		public int simulationResolution; //Field offset: 0x0
		public int butterflyCount; //Field offset: 0x4
		public int bufferOffset; //Field offset: 0x8
		public bool columnPass; //Field offset: 0xC
		[ReadOnly]
		public NativeArray<float4> HtRealBufferInput; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float4> HtImaginaryBufferInput; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> pingPongArray; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		public NativeArray<uint4> textureIndicesArray; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float4> HtRealBufferOutput; //Field offset: 0x50
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float4> HtImaginaryBufferOutput; //Field offset: 0x60

		private void ButterflyPass(uint passIndex, uint x, uint t0, uint t1, int ppOffset, out float3 resultR, out float3 resultI) { }

		public override void Execute(int index) { }

		private void GetButterflyValues(uint passIndex, uint x, out uint2 indices, out float2 weights) { }

		private uint2 reversebits_uint2(uint2 input) { }

	}

	[BurstCompile]
	public struct PhillipsSpectrumInitialization : IJobParallelFor
	{
		public int simulationResolution; //Field offset: 0x0
		public int waterSampleOffset; //Field offset: 0x4
		public int sliceIndex; //Field offset: 0x8
		public int bufferOffset; //Field offset: 0xC
		public float windSpeed; //Field offset: 0x10
		public float windOrientation; //Field offset: 0x14
		public float directionDampner; //Field offset: 0x18
		public float patchSize; //Field offset: 0x1C
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float2> H0Buffer; //Field offset: 0x20

		public override void Execute(int index) { }

		private float Phillips(float2 k, float2 w, float V, float directionDampener, float patchSize) { }

	}

	internal const float k_EarthGravity = 9,81; //Field offset: 0x0
	internal const float k_OneOverSqrt2 = 0,70710677; //Field offset: 0x0
	internal const float k_PhillipsAmplitudeScalar = 0,2; //Field offset: 0x0
	internal const int k_NoiseFunctionOffset = 64; //Field offset: 0x0

	public WaterCPUSimulation() { }

	internal static float2 ComplexExp(float arg) { }

	internal static float2 ComplexMult(float2 a, float2 b) { }

	internal static float GaussianDis(float u, float v) { }

	internal static float4 WaterHashFunctionFloat4(uint3 p) { }

	internal static uint4 WaterHashFunctionUInt4(uint3 coord) { }

}

