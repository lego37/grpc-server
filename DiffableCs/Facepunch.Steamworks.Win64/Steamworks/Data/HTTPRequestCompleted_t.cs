namespace Steamworks.Data;

internal struct HTTPRequestCompleted_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint Request; //Field offset: 0x0
	internal ulong ContextValue; //Field offset: 0x8
	internal bool RequestSuccessful; //Field offset: 0x10
	internal HTTPStatusCode StatusCode; //Field offset: 0x14
	internal uint BodySize; //Field offset: 0x18

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTTPRequestCompleted_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

