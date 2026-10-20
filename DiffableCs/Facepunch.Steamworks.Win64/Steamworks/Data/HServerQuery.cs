namespace Steamworks.Data;

internal struct HServerQuery : IEquatable<HServerQuery>, IComparable<HServerQuery>
{
	public int Value; //Field offset: 0x0

	public override int CompareTo(HServerQuery other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HServerQuery p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HServerQuery a, HServerQuery b) { }

	public static HServerQuery op_Implicit(int value) { }

	public static int op_Implicit(HServerQuery value) { }

	public static bool op_Inequality(HServerQuery a, HServerQuery b) { }

	public virtual string ToString() { }

}

