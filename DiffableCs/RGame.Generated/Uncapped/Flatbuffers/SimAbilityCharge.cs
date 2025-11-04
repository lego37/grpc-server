namespace Uncapped.Flatbuffers;

public struct SimAbilityCharge : IFlatbufferObject
{
	private Struct __p; //Field offset: 0x0

	public uint AbilityId
	{
		 get { } //Length: 35
	}

	public int AvailableRecharges
	{
		 get { } //Length: 38
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public float Cooldown
	{
		 get { } //Length: 38
	}

	public float CurrentCharges
	{
		 get { } //Length: 38
	}

	public int MaxCharges
	{
		 get { } //Length: 38
	}

	public SimAbilityCharge __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<SimAbilityCharge> CreateSimAbilityCharge(FlatBufferBuilder builder, uint AbilityId, float CurrentCharges, int MaxCharges, int AvailableRecharges, float Cooldown) { }

	public uint get_AbilityId() { }

	public int get_AvailableRecharges() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_Cooldown() { }

	public float get_CurrentCharges() { }

	public int get_MaxCharges() { }

}

