namespace SimpleFileBrowser;

public class FileBrowserQuickLink : FileBrowserItem
{
	private string m_targetPath; //Field offset: 0x88

	public string TargetPath
	{
		 get { } //Length: 8
	}

	public FileBrowserQuickLink() { }

	public string get_TargetPath() { }

	public void SetQuickLink(Sprite icon, string name, string targetPath) { }

}

