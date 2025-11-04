namespace SimpleFileBrowser;

public static class FileBrowserHelpers
{

	public static void AppendBytesToFile(string targetPath, Byte[] bytes) { }

	private static void AppendFileToFile(string targetPath, string sourceFileToAppend) { }

	public static void AppendTextToFile(string targetPath, string text) { }

	public static void CopyDirectory(string sourcePath, string destinationPath) { }

	private static void CopyDirectoryRecursively(DirectoryInfo sourceDirectory, string destinationPath) { }

	public static void CopyFile(string sourcePath, string destinationPath) { }

	public static string CreateFileInDirectory(string directoryPath, string filename) { }

	public static string CreateFolderInDirectory(string directoryPath, string folderName) { }

	public static void DeleteDirectory(string path) { }

	public static void DeleteFile(string path) { }

	public static bool DirectoryExists(string path) { }

	public static bool FileExists(string path) { }

	public static string GetDirectoryName(string path) { }

	public static FileSystemEntry[] GetEntriesInDirectory(string path, bool extractOnlyLastSuffixFromExtensions) { }

	public static string GetFilename(string path) { }

	public static long GetFilesize(string path) { }

	public static DateTime GetLastModifiedDate(string path) { }

	public static bool IsDirectory(string path) { }

	public static void MoveDirectory(string sourcePath, string destinationPath) { }

	public static void MoveFile(string sourcePath, string destinationPath) { }

	public static Byte[] ReadBytesFromFile(string sourcePath) { }

	public static string ReadTextFromFile(string sourcePath) { }

	public static string RenameDirectory(string path, string newName) { }

	public static string RenameFile(string path, string newName) { }

	public static void WriteBytesToFile(string targetPath, Byte[] bytes) { }

	public static void WriteTextToFile(string targetPath, string text) { }

}

