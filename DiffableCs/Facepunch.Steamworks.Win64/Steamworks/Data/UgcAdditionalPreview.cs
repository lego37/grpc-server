namespace Steamworks.Data;

public struct UgcAdditionalPreview
{
	[CompilerGenerated]
	private string <UrlOrVideoID>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <OriginalFileName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ItemPreviewType <ItemPreviewType>k__BackingField; //Field offset: 0x10

	public private ItemPreviewType ItemPreviewType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public private string OriginalFileName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string UrlOrVideoID
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal UgcAdditionalPreview(string urlOrVideoID, string originalFileName, ItemPreviewType itemPreviewType) { }

	[CompilerGenerated]
	[IsReadOnly]
	public ItemPreviewType get_ItemPreviewType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_OriginalFileName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_UrlOrVideoID() { }

	[CompilerGenerated]
	private void set_ItemPreviewType(ItemPreviewType value) { }

	[CompilerGenerated]
	private void set_OriginalFileName(string value) { }

	[CompilerGenerated]
	private void set_UrlOrVideoID(string value) { }

}

