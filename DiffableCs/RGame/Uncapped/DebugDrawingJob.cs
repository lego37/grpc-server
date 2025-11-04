namespace Uncapped;

[BurstCompile]
public struct DebugDrawingJob : IJob
{
	public CommandBuilder Builder; //Field offset: 0x0
	[NativeDisableContainerSafetyRestriction]
	[ReadOnly]
	public NativeArray<float3> PayLoad0; //Field offset: 0x18
	[NativeDisableContainerSafetyRestriction]
	[ReadOnly]
	public NativeArray<float3> PayLoad1; //Field offset: 0x28
	[NativeDisableContainerSafetyRestriction]
	[ReadOnly]
	public NativeArray<Color> Color; //Field offset: 0x38
	[NativeDisableContainerSafetyRestriction]
	[ReadOnly]
	public NativeArray<ShapeType> ShapeType; //Field offset: 0x48
	[NativeDisableContainerSafetyRestriction]
	[ReadOnly]
	public NativeArray<FixedString128Bytes> Text; //Field offset: 0x58
	[NativeDisableContainerSafetyRestriction]
	[ReadOnly]
	public NativeArray<Single> ExpireTime; //Field offset: 0x68
	[ReadOnly]
	public float TimeNow; //Field offset: 0x78
	[ReadOnly]
	public int Label; //Field offset: 0x7C
	[ReadOnly]
	public float LineWidth; //Field offset: 0x80
	[NativeDisableContainerSafetyRestriction]
	[ReadOnly]
	public NativeArray<Int32> ActiveLabels; //Field offset: 0x88
	[NativeDisableContainerSafetyRestriction]
	public NativeArray<Boolean> BatchDone; //Field offset: 0x98
	[ReadOnly]
	public bool PerspectiveFlipped; //Field offset: 0xA8

	public override void Execute() { }

	private bool IsCommandComplete(int index) { }

}

