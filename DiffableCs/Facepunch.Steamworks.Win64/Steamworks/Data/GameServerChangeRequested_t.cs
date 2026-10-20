namespace Steamworks.Data;

internal struct GameServerChangeRequested_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Byte[] Server; //Field offset: 0x0
	internal Byte[] Password; //Field offset: 0x8

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GameServerChangeRequested_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

	internal string PasswordUTF8() { }

	internal string ServerUTF8() { }

}

