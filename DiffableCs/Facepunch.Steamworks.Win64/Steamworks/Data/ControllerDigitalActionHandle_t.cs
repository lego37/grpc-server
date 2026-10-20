namespace Steamworks.Data;

internal struct ControllerDigitalActionHandle_t : IEquatable<ControllerDigitalActionHandle_t>, IComparable<ControllerDigitalActionHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(ControllerDigitalActionHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(ControllerDigitalActionHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ControllerDigitalActionHandle_t a, ControllerDigitalActionHandle_t b) { }

	public static ControllerDigitalActionHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(ControllerDigitalActionHandle_t value) { }

	public static bool op_Inequality(ControllerDigitalActionHandle_t a, ControllerDigitalActionHandle_t b) { }

	public virtual string ToString() { }

}

