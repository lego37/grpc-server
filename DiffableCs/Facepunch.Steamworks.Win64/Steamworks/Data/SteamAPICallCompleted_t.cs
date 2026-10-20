namespace Steamworks.Data;

internal struct SteamAPICallCompleted_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong AsyncCall; //Field offset: 0x0
	internal int Callback; //Field offset: 0x8
	internal uint ParamCount; //Field offset: 0xC

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamAPICallCompleted_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

