namespace Steamworks.Data;

internal struct HServerListRequest : IEquatable<HServerListRequest>, IComparable<HServerListRequest>
{
	public IntPtr Value; //Field offset: 0x0

	public override int CompareTo(HServerListRequest other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HServerListRequest p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HServerListRequest a, HServerListRequest b) { }

	public static HServerListRequest op_Implicit(IntPtr value) { }

	public static IntPtr op_Implicit(HServerListRequest value) { }

	public static bool op_Inequality(HServerListRequest a, HServerListRequest b) { }

	public virtual string ToString() { }

}

