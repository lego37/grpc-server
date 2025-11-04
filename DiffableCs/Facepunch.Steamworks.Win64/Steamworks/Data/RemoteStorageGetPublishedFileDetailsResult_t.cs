namespace Steamworks.Data;

internal struct RemoteStorageGetPublishedFileDetailsResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal PublishedFileId PublishedFileId; //Field offset: 0x8
	internal AppId CreatorAppID; //Field offset: 0x10
	internal AppId ConsumerAppID; //Field offset: 0x14
	internal Byte[] Title; //Field offset: 0x18
	internal Byte[] Description; //Field offset: 0x20
	internal ulong File; //Field offset: 0x28
	internal ulong PreviewFile; //Field offset: 0x30
	internal ulong SteamIDOwner; //Field offset: 0x38
	internal uint TimeCreated; //Field offset: 0x40
	internal uint TimeUpdated; //Field offset: 0x44
	internal RemoteStoragePublishedFileVisibility Visibility; //Field offset: 0x48
	internal bool Banned; //Field offset: 0x4C
	internal Byte[] Tags; //Field offset: 0x50
	internal bool TagsTruncated; //Field offset: 0x58
	internal Byte[] PchFileName; //Field offset: 0x60
	internal int FileSize; //Field offset: 0x68
	internal int PreviewFileSize; //Field offset: 0x6C
	internal Byte[] URL; //Field offset: 0x70
	internal WorkshopFileType FileType; //Field offset: 0x78
	internal bool AcceptedForUse; //Field offset: 0x7C

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RemoteStorageGetPublishedFileDetailsResult_t() { }

	internal string DescriptionUTF8() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

	internal string PchFileNameUTF8() { }

	internal string TagsUTF8() { }

	internal string TitleUTF8() { }

	internal string URLUTF8() { }

}

