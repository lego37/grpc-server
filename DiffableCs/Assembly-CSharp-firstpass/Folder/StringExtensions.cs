namespace Folder;

[Extension]
public static class StringExtensions
{

	[Extension]
	public static T[] LoadFolder(string str) { }

	[Extension]
	public static FolderInfo ToFolderInfo(string str) { }

	[Extension]
	public static string WithoutFileName(string str) { }

	[Extension]
	public static string WithoutLastFolder(string str) { }

}

