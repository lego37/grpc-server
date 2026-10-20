namespace Steamworks.Data;

internal struct GSGameplayStats_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal int Rank; //Field offset: 0x4
	internal uint TotalConnects; //Field offset: 0x8
	internal uint TotalMinutesPlayed; //Field offset: 0xC

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GSGameplayStats_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

