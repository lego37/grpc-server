namespace Steamworks.Data;

internal struct FavoritesListChanged_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint IP; //Field offset: 0x0
	internal uint QueryPort; //Field offset: 0x4
	internal uint ConnPort; //Field offset: 0x8
	internal uint AppID; //Field offset: 0xC
	internal uint Flags; //Field offset: 0x10
	internal bool Add; //Field offset: 0x14
	internal uint AccountId; //Field offset: 0x18

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static FavoritesListChanged_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

