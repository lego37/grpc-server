namespace Steamworks.Data;

internal struct GSClientAchievementStatus_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamID; //Field offset: 0x0
	internal Byte[] PchAchievement; //Field offset: 0x8
	internal bool Unlocked; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GSClientAchievementStatus_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

	internal string PchAchievementUTF8() { }

}

