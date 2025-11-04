namespace Steamworks.Data;

internal struct ControllerActionSetHandle_t : IEquatable<ControllerActionSetHandle_t>, IComparable<ControllerActionSetHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(ControllerActionSetHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(ControllerActionSetHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ControllerActionSetHandle_t a, ControllerActionSetHandle_t b) { }

	public static ControllerActionSetHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(ControllerActionSetHandle_t value) { }

	public static bool op_Inequality(ControllerActionSetHandle_t a, ControllerActionSetHandle_t b) { }

	public virtual string ToString() { }

}

