namespace Steamworks.Data;

internal struct UserAchievementStored_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong GameID; //Field offset: 0x0
	internal bool GroupAchievement; //Field offset: 0x8
	internal Byte[] AchievementName; //Field offset: 0x10
	internal uint CurProgress; //Field offset: 0x18
	internal uint MaxProgress; //Field offset: 0x1C

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static UserAchievementStored_t() { }

	internal string AchievementNameUTF8() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

