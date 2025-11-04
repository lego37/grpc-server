namespace Steamworks.Data;

internal struct RTime32 : IEquatable<RTime32>, IComparable<RTime32>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(RTime32 other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(RTime32 p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(RTime32 a, RTime32 b) { }

	public static RTime32 op_Implicit(uint value) { }

	public static uint op_Implicit(RTime32 value) { }

	public static bool op_Inequality(RTime32 a, RTime32 b) { }

	public virtual string ToString() { }

}

