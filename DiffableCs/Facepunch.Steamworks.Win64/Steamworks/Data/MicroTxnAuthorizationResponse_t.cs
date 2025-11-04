namespace Steamworks.Data;

internal struct MicroTxnAuthorizationResponse_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint AppID; //Field offset: 0x0
	internal ulong OrderID; //Field offset: 0x8
	internal byte Authorized; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static MicroTxnAuthorizationResponse_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

