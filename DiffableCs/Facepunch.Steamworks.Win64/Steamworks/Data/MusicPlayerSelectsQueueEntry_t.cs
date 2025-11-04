namespace Steamworks.Data;

internal struct MusicPlayerSelectsQueueEntry_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal int NID; //Field offset: 0x0

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static MusicPlayerSelectsQueueEntry_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

