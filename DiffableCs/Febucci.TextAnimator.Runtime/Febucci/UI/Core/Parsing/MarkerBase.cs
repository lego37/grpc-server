namespace Febucci.UI.Core.Parsing;

public abstract class MarkerBase : IComparable<MarkerBase>
{
	public readonly string name; //Field offset: 0x10
	public readonly int index; //Field offset: 0x18
	internal readonly int internalOrder; //Field offset: 0x1C
	public String[] parameters; //Field offset: 0x20

	public MarkerBase(string name, int index, int internalOrder, String[] parameters) { }

	public override int CompareTo(MarkerBase other) { }

	public virtual string ToString() { }

}

