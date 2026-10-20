namespace Steamworks.Data;

internal struct AvatarImageLoaded_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamID; //Field offset: 0x0
	internal int Image; //Field offset: 0x8
	internal int Wide; //Field offset: 0xC
	internal int Tall; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static AvatarImageLoaded_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

