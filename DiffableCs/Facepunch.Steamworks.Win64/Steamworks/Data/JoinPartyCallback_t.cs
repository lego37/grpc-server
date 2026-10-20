namespace Steamworks.Data;

internal struct JoinPartyCallback_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong BeaconID; //Field offset: 0x8
	internal ulong SteamIDBeaconOwner; //Field offset: 0x10
	internal Byte[] ConnectString; //Field offset: 0x18

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static JoinPartyCallback_t() { }

	internal string ConnectStringUTF8() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

