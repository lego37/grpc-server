namespace Steamworks.Ugc;

public struct PublishResult
{
	public Result Result; //Field offset: 0x0
	public PublishedFileId FileId; //Field offset: 0x8
	public bool NeedsWorkshopAgreement; //Field offset: 0x10

	public bool Success
	{
		 get { } //Length: 7
	}

	public bool get_Success() { }

}

