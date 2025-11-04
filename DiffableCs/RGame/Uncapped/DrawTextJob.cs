namespace Uncapped;

[BurstCompile]
public struct DrawTextJob : IJob
{
	public const float Duration = 3; //Field offset: 0x0
	public CommandBuilder Builder; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<Vector3> StartPos; //Field offset: 0x18
	[ReadOnly]
	public NativeArray<FixedString32Bytes> Text; //Field offset: 0x28
	[ReadOnly]
	public NativeArray<Color> Color; //Field offset: 0x38
	[ReadOnly]
	public NativeArray<Single> ExpireTime; //Field offset: 0x48
	public float TimeNow; //Field offset: 0x58

	public override void Execute() { }

}

