namespace Steamworks.Data;

internal struct RegisterActivationCodeResponse_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal RegisterActivationCodeResult Result; //Field offset: 0x0
	internal uint PackageRegistered; //Field offset: 0x4

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RegisterActivationCodeResponse_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

