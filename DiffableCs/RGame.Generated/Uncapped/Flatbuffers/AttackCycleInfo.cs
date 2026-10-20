namespace Uncapped.Flatbuffers;

public struct AttackCycleInfo : IFlatbufferObject
{
	private Struct __p; //Field offset: 0x0

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public float CycleLength
	{
		 get { } //Length: 38
	}

	public float CycleProgress
	{
		 get { } //Length: 38
	}

	public float ElapsedTime
	{
		 get { } //Length: 38
	}

	public AttackCycleState State
	{
		 get { } //Length: 98
	}

	public AttackCycleInfo __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<AttackCycleInfo> CreateAttackCycleInfo(FlatBufferBuilder builder, AttackCycleState State, float CycleProgress, float ElapsedTime, float CycleLength) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_CycleLength() { }

	public float get_CycleProgress() { }

	public float get_ElapsedTime() { }

	public AttackCycleState get_State() { }

}

