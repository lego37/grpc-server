namespace Steamworks.Data;

internal struct NumberOfCurrentPlayers_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal byte Success; //Field offset: 0x0
	internal int CPlayers; //Field offset: 0x4

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static NumberOfCurrentPlayers_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

