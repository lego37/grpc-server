namespace Uncapped;

public interface IIntegerElement : IComparable
{

	public uint ID
	{
		 get { } //Length: 0
	}

	public uint get_ID() { }

	public string GetName() { }

	private int System.IComparable.CompareTo(object obj) { }

}

