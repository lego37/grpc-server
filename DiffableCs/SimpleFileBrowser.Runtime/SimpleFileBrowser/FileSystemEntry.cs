namespace SimpleFileBrowser;

public struct FileSystemEntry
{
	public readonly string Path; //Field offset: 0x0
	public readonly string Name; //Field offset: 0x8
	public readonly string Extension; //Field offset: 0x10
	public readonly FileAttributes Attributes; //Field offset: 0x18

	public bool IsDirectory
	{
		 get { } //Length: 9
	}

	public FileSystemEntry(string path, string name, string extension, bool isDirectory) { }

	public FileSystemEntry(FileSystemInfo fileInfo, string extension) { }

	public bool get_IsDirectory() { }

}

