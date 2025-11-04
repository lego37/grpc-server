namespace Steamworks.Data;

internal struct SetPersonaNameResponse_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal bool Success; //Field offset: 0x0
	internal bool LocalSuccess; //Field offset: 0x1
	internal Result Result; //Field offset: 0x4

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SetPersonaNameResponse_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

