namespace Steamworks.Data;

internal struct InputActionSetHandle_t : IEquatable<InputActionSetHandle_t>, IComparable<InputActionSetHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(InputActionSetHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(InputActionSetHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(InputActionSetHandle_t a, InputActionSetHandle_t b) { }

	public static InputActionSetHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(InputActionSetHandle_t value) { }

	public static bool op_Inequality(InputActionSetHandle_t a, InputActionSetHandle_t b) { }

	public virtual string ToString() { }

}

