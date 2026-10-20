namespace Uncapped;

public interface IIntTable
{

	public IIntegerElement[] Elements
	{
		 get { } //Length: 0
	}

	public Type ElementType
	{
		 get { } //Length: 0
	}

	public string FirstElementName
	{
		 get { } //Length: 0
	}

	public bool HasCustomKey
	{
		 get { } //Length: 0
	}

	public Type TableType
	{
		 get { } //Length: 0
	}

	public bool Contains(uint id) { }

	public IIntegerElement[] get_Elements() { }

	public Type get_ElementType() { }

	public string get_FirstElementName() { }

	public bool get_HasCustomKey() { }

	public Type get_TableType() { }

	public IIntegerElement GetElementByID(uint id) { }

	public void RebuildFastLookup() { }

}

