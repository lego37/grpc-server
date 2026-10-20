namespace Steamworks.Data;

internal struct InputAnalogActionHandle_t : IEquatable<InputAnalogActionHandle_t>, IComparable<InputAnalogActionHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(InputAnalogActionHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(InputAnalogActionHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(InputAnalogActionHandle_t a, InputAnalogActionHandle_t b) { }

	public static InputAnalogActionHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(InputAnalogActionHandle_t value) { }

	public static bool op_Inequality(InputAnalogActionHandle_t a, InputAnalogActionHandle_t b) { }

	public virtual string ToString() { }

}

