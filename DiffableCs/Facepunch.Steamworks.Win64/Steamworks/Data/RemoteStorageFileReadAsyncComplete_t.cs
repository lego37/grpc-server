namespace Steamworks.Data;

internal struct RemoteStorageFileReadAsyncComplete_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong FileReadAsync; //Field offset: 0x0
	internal Result Result; //Field offset: 0x8
	internal uint Offset; //Field offset: 0xC
	internal uint Read; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RemoteStorageFileReadAsyncComplete_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

