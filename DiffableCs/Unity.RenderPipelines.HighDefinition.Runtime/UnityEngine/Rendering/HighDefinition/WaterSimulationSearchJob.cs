namespace UnityEngine.Rendering.HighDefinition;

[BurstCompile]
public struct WaterSimulationSearchJob : IJobParallelFor
{
	public WaterSimSearchData simSearchData; //Field offset: 0x0
	[NativeDisableParallelForRestriction]
	[ReadOnly]
	public NativeArray<float3> targetPositionBuffer; //Field offset: 0xC8
	[NativeDisableParallelForRestriction]
	[ReadOnly]
	public NativeArray<float3> startPositionBuffer; //Field offset: 0xD8
	public float error; //Field offset: 0xE8
	public int maxIterations; //Field offset: 0xEC
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<Single> heightBuffer; //Field offset: 0xF0
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<Single> errorBuffer; //Field offset: 0x100
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<float3> candidateLocationBuffer; //Field offset: 0x110
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<Int32> stepCountBuffer; //Field offset: 0x120

	public override void Execute(int index) { }

}

