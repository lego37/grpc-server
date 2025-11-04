namespace Steamworks.Data;

internal struct UGCFileWriteStreamHandle_t : IEquatable<UGCFileWriteStreamHandle_t>, IComparable<UGCFileWriteStreamHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(UGCFileWriteStreamHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(UGCFileWriteStreamHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(UGCFileWriteStreamHandle_t a, UGCFileWriteStreamHandle_t b) { }

	public static UGCFileWriteStreamHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(UGCFileWriteStreamHandle_t value) { }

	public static bool op_Inequality(UGCFileWriteStreamHandle_t a, UGCFileWriteStreamHandle_t b) { }

	public virtual string ToString() { }

}

