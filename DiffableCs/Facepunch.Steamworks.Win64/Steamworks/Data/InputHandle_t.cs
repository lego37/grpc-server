namespace Steamworks.Data;

internal struct InputHandle_t : IEquatable<InputHandle_t>, IComparable<InputHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(InputHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(InputHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(InputHandle_t a, InputHandle_t b) { }

	public static InputHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(InputHandle_t value) { }

	public static bool op_Inequality(InputHandle_t a, InputHandle_t b) { }

	public virtual string ToString() { }

}

