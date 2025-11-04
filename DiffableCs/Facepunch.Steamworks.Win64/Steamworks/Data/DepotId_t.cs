namespace Steamworks.Data;

internal struct DepotId_t : IEquatable<DepotId_t>, IComparable<DepotId_t>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(DepotId_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(DepotId_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(DepotId_t a, DepotId_t b) { }

	public static DepotId_t op_Implicit(uint value) { }

	public static uint op_Implicit(DepotId_t value) { }

	public static bool op_Inequality(DepotId_t a, DepotId_t b) { }

	public virtual string ToString() { }

}

