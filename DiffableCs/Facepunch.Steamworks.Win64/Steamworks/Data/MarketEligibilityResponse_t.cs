namespace Steamworks.Data;

internal struct MarketEligibilityResponse_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal bool Allowed; //Field offset: 0x0
	internal MarketNotAllowedReasonFlags NotAllowedReason; //Field offset: 0x4
	internal uint TAllowedAtTime; //Field offset: 0x8
	internal int CdaySteamGuardRequiredDays; //Field offset: 0xC
	internal int CdayNewDeviceCooldown; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static MarketEligibilityResponse_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

