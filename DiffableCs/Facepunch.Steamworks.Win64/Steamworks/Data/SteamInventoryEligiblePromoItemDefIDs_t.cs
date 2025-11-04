namespace Steamworks.Data;

internal struct SteamInventoryEligiblePromoItemDefIDs_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong SteamID; //Field offset: 0x4
	internal int UmEligiblePromoItemDefs; //Field offset: 0xC
	internal bool CachedData; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamInventoryEligiblePromoItemDefIDs_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

