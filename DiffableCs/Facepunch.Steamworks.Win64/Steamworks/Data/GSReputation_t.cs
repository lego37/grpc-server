namespace Steamworks.Data;

internal struct GSReputation_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal uint ReputationScore; //Field offset: 0x4
	internal bool Banned; //Field offset: 0x8
	internal uint BannedIP; //Field offset: 0xC
	internal ushort BannedPort; //Field offset: 0x10
	internal ulong BannedGameID; //Field offset: 0x18
	internal uint BanExpires; //Field offset: 0x20

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GSReputation_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

