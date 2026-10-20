namespace Steamworks;

internal interface ICallbackData
{

	public CallbackType CallbackType
	{
		 get { } //Length: 0
	}

	public int DataSize
	{
		 get { } //Length: 0
	}

	public CallbackType get_CallbackType() { }

	public int get_DataSize() { }

}

