namespace Uncapped;

public struct Id : IEquatable<Id>, IComparable<Id>, IComparable
{
	public const uint IdMask = 1048575; //Field offset: 0x0
	public const uint VersionMask = 4293918720; //Field offset: 0x0
	public static readonly Id Invalid; //Field offset: 0x0
	[SerializeField]
	private uint _value; //Field offset: 0x0

	public uint Index
	{
		 get { } //Length: 8
	}

	public uint Version
	{
		 get { } //Length: 6
	}

	private static Id() { }

	internal Id(uint version, uint index) { }

	public override int CompareTo(Id other) { }

	public void Deconstruct(out uint version, out uint index) { }

	public override bool Equals(Id other) { }

	public virtual bool Equals(object obj) { }

	public uint get_Index() { }

	public uint get_Version() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Id lhs, Id rhs) { }

	public static Id op_Explicit(uint idValue) { }

	public static bool op_GreaterThan(Id lhs, Id rhs) { }

	public static bool op_GreaterThanOrEqual(Id lhs, Id rhs) { }

	public static uint op_Implicit(Id id) { }

	public static bool op_Inequality(Id lhs, Id rhs) { }

	public static bool op_LessThan(Id lhs, Id rhs) { }

	public static bool op_LessThanOrEqual(Id lhs, Id rhs) { }

	private override int System.IComparable.CompareTo(object obj) { }

	public virtual string ToString() { }

}

