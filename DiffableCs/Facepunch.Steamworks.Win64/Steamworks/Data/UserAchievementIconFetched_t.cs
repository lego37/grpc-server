namespace Steamworks.Data;

internal struct UserAchievementIconFetched_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal GameId GameID; //Field offset: 0x0
	internal Byte[] AchievementName; //Field offset: 0x8
	internal bool Achieved; //Field offset: 0x10
	internal int IconHandle; //Field offset: 0x14

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static UserAchievementIconFetched_t() { }

	internal string AchievementNameUTF8() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

