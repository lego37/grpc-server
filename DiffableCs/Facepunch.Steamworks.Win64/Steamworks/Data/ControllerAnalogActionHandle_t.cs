namespace Steamworks.Data;

internal struct ControllerAnalogActionHandle_t : IEquatable<ControllerAnalogActionHandle_t>, IComparable<ControllerAnalogActionHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(ControllerAnalogActionHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(ControllerAnalogActionHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ControllerAnalogActionHandle_t a, ControllerAnalogActionHandle_t b) { }

	public static ControllerAnalogActionHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(ControllerAnalogActionHandle_t value) { }

	public static bool op_Inequality(ControllerAnalogActionHandle_t a, ControllerAnalogActionHandle_t b) { }

	public virtual string ToString() { }

}

