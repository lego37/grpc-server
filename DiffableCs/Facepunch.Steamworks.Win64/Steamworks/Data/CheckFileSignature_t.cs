namespace Steamworks.Data;

internal struct CheckFileSignature_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal CheckFileSignature CheckFileSignature; //Field offset: 0x0

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static CheckFileSignature_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

