namespace Doozy.Runtime.Common.Extensions;

[Extension]
public static class EnumerableExtensions
{

	[Extension]
	public static HashSet<T> ToHashSet(IEnumerable<T> source, IEqualityComparer<T> comparer = null) { }

}

