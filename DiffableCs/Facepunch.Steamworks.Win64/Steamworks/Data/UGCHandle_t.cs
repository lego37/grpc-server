namespace Steamworks.Data;

internal struct UGCHandle_t : IEquatable<UGCHandle_t>, IComparable<UGCHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(UGCHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(UGCHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(UGCHandle_t a, UGCHandle_t b) { }

	public static UGCHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(UGCHandle_t value) { }

	public static bool op_Inequality(UGCHandle_t a, UGCHandle_t b) { }

	public virtual string ToString() { }

}

