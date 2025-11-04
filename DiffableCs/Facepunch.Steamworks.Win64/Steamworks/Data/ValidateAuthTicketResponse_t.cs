namespace Steamworks.Data;

internal struct ValidateAuthTicketResponse_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamID; //Field offset: 0x0
	internal AuthResponse AuthSessionResponse; //Field offset: 0x8
	internal ulong OwnerSteamID; //Field offset: 0xC

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static ValidateAuthTicketResponse_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

