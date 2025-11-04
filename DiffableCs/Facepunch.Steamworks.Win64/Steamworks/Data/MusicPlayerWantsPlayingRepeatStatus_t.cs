namespace Steamworks.Data;

internal struct MusicPlayerWantsPlayingRepeatStatus_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal int PlayingRepeatStatus; //Field offset: 0x0

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static MusicPlayerWantsPlayingRepeatStatus_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

