namespace Steamworks.Data;

internal struct ReservationNotificationCallback_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong BeaconID; //Field offset: 0x0
	internal ulong SteamIDJoiner; //Field offset: 0x8

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static ReservationNotificationCallback_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

