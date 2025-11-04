namespace Steamworks.Data;

internal struct FileDetailsResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong FileSize; //Field offset: 0x8
	internal Byte[] FileSHA; //Field offset: 0x10
	internal uint Flags; //Field offset: 0x18

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static FileDetailsResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

