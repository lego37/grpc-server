namespace Steamworks.Data;

internal struct SteamInventoryStartPurchaseResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong OrderID; //Field offset: 0x8
	internal ulong TransID; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamInventoryStartPurchaseResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

