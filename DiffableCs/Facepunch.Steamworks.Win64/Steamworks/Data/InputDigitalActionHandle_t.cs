namespace Steamworks.Data;

internal struct InputDigitalActionHandle_t : IEquatable<InputDigitalActionHandle_t>, IComparable<InputDigitalActionHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(InputDigitalActionHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(InputDigitalActionHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(InputDigitalActionHandle_t a, InputDigitalActionHandle_t b) { }

	public static InputDigitalActionHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(InputDigitalActionHandle_t value) { }

	public static bool op_Inequality(InputDigitalActionHandle_t a, InputDigitalActionHandle_t b) { }

	public virtual string ToString() { }

}

