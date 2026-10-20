namespace Steamworks.Data;

internal struct HHTMLBrowser : IEquatable<HHTMLBrowser>, IComparable<HHTMLBrowser>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(HHTMLBrowser other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HHTMLBrowser p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HHTMLBrowser a, HHTMLBrowser b) { }

	public static HHTMLBrowser op_Implicit(uint value) { }

	public static uint op_Implicit(HHTMLBrowser value) { }

	public static bool op_Inequality(HHTMLBrowser a, HHTMLBrowser b) { }

	public virtual string ToString() { }

}

