namespace Steamworks.Data;

internal struct AppProofOfPurchaseKeyResponse_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal uint AppID; //Field offset: 0x4
	internal uint CchKeyLength; //Field offset: 0x8
	internal Byte[] Key; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static AppProofOfPurchaseKeyResponse_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

	internal string KeyUTF8() { }

}

