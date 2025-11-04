namespace Uncapped.Extensions;

[Extension]
public static class EnumerableExtensions
{

	[Extension]
	public static IEnumerable<T> AllOrNothing(IEnumerable<T> items, Func<T, Boolean> predicate) { }

	[Extension]
	public static IEnumerable<T> AnyOrNothing(IEnumerable<T> items, Func<T, Boolean> predicate) { }

	[Extension]
	public static T ExactlyOne(IEnumerable<T> items) { }

	[Extension]
	public static T ExactlyOne(IEnumerator<T> enumerator) { }

	[Extension]
	public static T ExactlyOneOrDefault(IEnumerable<T> items) { }

	[Extension]
	public static T ExactlyOneOrDefault(IEnumerator<T> enumerator) { }

	[Extension]
	public static bool HasExactlyOne(IEnumerable<T> items) { }

	[Extension]
	public static bool HasExactlyOne(IEnumerator<T> enumerator) { }

}

