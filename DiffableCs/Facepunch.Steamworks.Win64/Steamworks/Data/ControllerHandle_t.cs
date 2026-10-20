namespace Steamworks.Data;

internal struct ControllerHandle_t : IEquatable<ControllerHandle_t>, IComparable<ControllerHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(ControllerHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(ControllerHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ControllerHandle_t a, ControllerHandle_t b) { }

	public static ControllerHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(ControllerHandle_t value) { }

	public static bool op_Inequality(ControllerHandle_t a, ControllerHandle_t b) { }

	public virtual string ToString() { }

}

