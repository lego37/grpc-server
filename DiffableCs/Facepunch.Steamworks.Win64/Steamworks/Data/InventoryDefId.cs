namespace Steamworks.Data;

public struct InventoryDefId : IEquatable<InventoryDefId>, IComparable<InventoryDefId>
{
	public int Value; //Field offset: 0x0

	public override int CompareTo(InventoryDefId other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(InventoryDefId p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(InventoryDefId a, InventoryDefId b) { }

	public static InventoryDefId op_Implicit(int value) { }

	public static int op_Implicit(InventoryDefId value) { }

	public static bool op_Inequality(InventoryDefId a, InventoryDefId b) { }

	public virtual string ToString() { }

}

