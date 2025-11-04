namespace Steamworks.Data;

internal struct RemoteStorageEnumerateWorkshopFilesResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal int ResultsReturned; //Field offset: 0x4
	internal int TotalResultCount; //Field offset: 0x8
	internal PublishedFileId[] GPublishedFileId; //Field offset: 0x10
	internal Single[] GScore; //Field offset: 0x18
	internal AppId AppId; //Field offset: 0x20
	internal uint StartIndex; //Field offset: 0x24

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RemoteStorageEnumerateWorkshopFilesResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

