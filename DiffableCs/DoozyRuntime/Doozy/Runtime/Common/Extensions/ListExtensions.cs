namespace Doozy.Runtime.Common.Extensions;

[Extension]
public static class ListExtensions
{

	[Extension]
	public static T GetRandomItem(List<T> target) { }

	[Extension]
	public static List<T> RemoveNulls(List<T> target) { }

	[Extension]
	public static List<T> Shuffle(List<T> target) { }

}

