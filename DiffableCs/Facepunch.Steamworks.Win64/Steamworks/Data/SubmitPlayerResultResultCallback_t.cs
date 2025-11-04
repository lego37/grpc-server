namespace Steamworks.Data;

internal struct SubmitPlayerResultResultCallback_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong UllUniqueGameID; //Field offset: 0x4
	internal ulong SteamIDPlayer; //Field offset: 0xC

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SubmitPlayerResultResultCallback_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

