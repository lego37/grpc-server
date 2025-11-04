namespace Uncapped;

public interface IIntKey
{

	public uint ID
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public uint get_ID() { }

	public string get_Name() { }

	public uint ToProto() { }

}

