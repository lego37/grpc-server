namespace Steamworks.Data;

internal struct UGCQueryHandle_t : IEquatable<UGCQueryHandle_t>, IComparable<UGCQueryHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(UGCQueryHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(UGCQueryHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(UGCQueryHandle_t a, UGCQueryHandle_t b) { }

	public static UGCQueryHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(UGCQueryHandle_t value) { }

	public static bool op_Inequality(UGCQueryHandle_t a, UGCQueryHandle_t b) { }

	public virtual string ToString() { }

}

