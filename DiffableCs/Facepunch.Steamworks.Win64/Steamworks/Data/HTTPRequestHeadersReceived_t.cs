namespace Steamworks.Data;

internal struct HTTPRequestHeadersReceived_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint Request; //Field offset: 0x0
	internal ulong ContextValue; //Field offset: 0x8

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTTPRequestHeadersReceived_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

