namespace System.IO;

public sealed class DirectoryInfo : FileSystemInfo
{

	public DirectoryInfo Parent
	{
		 get { } //Length: 460
	}

	public DirectoryInfo(string path) { }

	internal DirectoryInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false) { }

	private DirectoryInfo(SerializationInfo info, StreamingContext context) { }

	public void Create() { }

	public IEnumerable<FileInfo> EnumerateFiles(string searchPattern, SearchOption searchOption) { }

	public IEnumerable<FileInfo> EnumerateFiles(string searchPattern, EnumerationOptions enumerationOptions) { }

	public DirectoryInfo get_Parent() { }

	public DirectoryInfo[] GetDirectories() { }

	public DirectoryInfo[] GetDirectories(string searchPattern, EnumerationOptions enumerationOptions) { }

	public FileInfo[] GetFiles() { }

	public FileInfo[] GetFiles(string searchPattern) { }

	public FileInfo[] GetFiles(string searchPattern, EnumerationOptions enumerationOptions) { }

	public FileSystemInfo[] GetFileSystemInfos() { }

	public FileSystemInfo[] GetFileSystemInfos(string searchPattern, EnumerationOptions enumerationOptions) { }

	private void Init(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false) { }

	internal static IEnumerable<FileSystemInfo> InternalEnumerateInfos(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options) { }

}

