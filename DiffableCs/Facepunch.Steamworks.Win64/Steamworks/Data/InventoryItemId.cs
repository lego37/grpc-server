namespace Steamworks.Data;

public struct InventoryItemId : IEquatable<InventoryItemId>, IComparable<InventoryItemId>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(InventoryItemId other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(InventoryItemId p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(InventoryItemId a, InventoryItemId b) { }

	public static InventoryItemId op_Implicit(ulong value) { }

	public static ulong op_Implicit(InventoryItemId value) { }

	public static bool op_Inequality(InventoryItemId a, InventoryItemId b) { }

	public virtual string ToString() { }

}

