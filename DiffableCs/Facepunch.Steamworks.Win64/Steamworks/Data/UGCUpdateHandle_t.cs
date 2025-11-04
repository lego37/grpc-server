namespace Steamworks.Data;

internal struct UGCUpdateHandle_t : IEquatable<UGCUpdateHandle_t>, IComparable<UGCUpdateHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(UGCUpdateHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(UGCUpdateHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(UGCUpdateHandle_t a, UGCUpdateHandle_t b) { }

	public static UGCUpdateHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(UGCUpdateHandle_t value) { }

	public static bool op_Inequality(UGCUpdateHandle_t a, UGCUpdateHandle_t b) { }

	public virtual string ToString() { }

}

