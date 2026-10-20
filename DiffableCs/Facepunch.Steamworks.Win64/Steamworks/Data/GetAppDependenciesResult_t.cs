namespace Steamworks.Data;

internal struct GetAppDependenciesResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal PublishedFileId PublishedFileId; //Field offset: 0x8
	internal AppId[] GAppIDs; //Field offset: 0x10
	internal uint NumAppDependencies; //Field offset: 0x18
	internal uint TotalNumAppDependencies; //Field offset: 0x1C

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GetAppDependenciesResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

