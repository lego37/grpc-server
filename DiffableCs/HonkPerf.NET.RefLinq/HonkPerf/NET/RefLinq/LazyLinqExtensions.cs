namespace HonkPerf.NET.RefLinq;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class LazyLinqExtensions
{

	[Extension]
	[NullableContext(0)]
	public static RefLinqEnumerable<T, Concat`3<T, TEnumerator1, TEnumerator2>> Concat(RefLinqEnumerable<T, TEnumerator1> seq1, RefLinqEnumerable<T, TEnumerator2> seq2) { }

	[Extension]
	public static RefLinqEnumerable<U, Select`4<T, U, PureValueDelegate`2<T, U>, TPrevious>> Select(RefLinqEnumerable<T, TPrevious> prev, Func<T, U> map) { }

	[Extension]
	public static RefLinqEnumerable<U, Select`4<T, U, CapturingValueDelegate`3<T, TCapture, U>, TPrevious>> Select(RefLinqEnumerable<T, TPrevious> prev, Func<T, TCapture, U> map, TCapture capture) { }

	[Extension]
	public static RefLinqEnumerable<U, Select`4<T, U, TDelegate, TPrevious>> Select(RefLinqEnumerable<T, TPrevious> prev, TDelegate map, U typeInferenceHint = null) { }

	[Extension]
	[NullableContext(0)]
	public static RefLinqEnumerable<T, SelectMany`3<T, TEnumerator, TEnumeratorOfEnumerators>> SelectMany(RefLinqEnumerable<RefLinqEnumerable`2<T, TEnumerator>, TEnumeratorOfEnumerators> prev) { }

	[Extension]
	[NullableContext(0)]
	public static RefLinqEnumerable<U, SelectMany`3<U, TUEnumerator, Select`4<T, RefLinqEnumerable`2<U, TUEnumerator>, TDelegate, TEnumerator>>> SelectMany(RefLinqEnumerable<T, TEnumerator> prev, TDelegate func) { }

	[Extension]
	[NullableContext(0)]
	public static RefLinqEnumerable<U, SelectMany`3<U, TUEnumerator, Select`4<T, RefLinqEnumerable`2<U, TUEnumerator>, PureValueDelegate`2<T, RefLinqEnumerable`2<U, TUEnumerator>>, TEnumerator>>> SelectMany(RefLinqEnumerable<T, TEnumerator> prev, Func<T, RefLinqEnumerable`2<U, TUEnumerator>> func) { }

	[Extension]
	public static RefLinqEnumerable<U, SelectMany`3<U, TUEnumerator, Select`4<T, RefLinqEnumerable`2<U, TUEnumerator>, CapturingValueDelegate`3<T, TCapture, RefLinqEnumerable`2<U, TUEnumerator>>, TEnumerator>>> SelectMany(RefLinqEnumerable<T, TEnumerator> prev, Func<T, TCapture, RefLinqEnumerable`2<U, TUEnumerator>> func, TCapture capture) { }

	[Extension]
	[NullableContext(0)]
	public static RefLinqEnumerable<T, Skip`2<T, TPrevious>> Skip(RefLinqEnumerable<T, TPrevious> prev, int toSkip) { }

	[Extension]
	[NullableContext(0)]
	public static RefLinqEnumerable<T, Take`2<T, TPrevious>> Take(RefLinqEnumerable<T, TPrevious> prev, int toTake) { }

	[Extension]
	public static RefLinqEnumerable<T, TakeWhile`3<T, TPrevious, TDelegate>> TakeWhile(RefLinqEnumerable<T, TPrevious> prev, TDelegate predicate) { }

	[Extension]
	public static RefLinqEnumerable<T, TakeWhile`3<T, TPrevious, PureValueDelegate`2<T, Boolean>>> TakeWhile(RefLinqEnumerable<T, TPrevious> prev, Func<T, Boolean> predicate) { }

	[Extension]
	public static RefLinqEnumerable<T, TakeWhile`3<T, TPrevious, CapturingValueDelegate`3<T, TCapture, Boolean>>> TakeWhile(RefLinqEnumerable<T, TPrevious> prev, Func<T, TCapture, Boolean> predicate, TCapture capture) { }

	[Extension]
	public static RefLinqEnumerable<T, IReadOnlyListEnumerator`1<T>> ToRefLinq(IReadOnlyList<T> c) { }

	[Extension]
	public static RefLinqEnumerable<T, ArrayEnumerator`1<T>> ToRefLinq(T[] c) { }

	[Extension]
	[NullableContext(0)]
	public static RefLinqEnumerable<T, FixedReadOnlySpanEnumerator`1<T>> ToRefLinq(FixedReadOnlySpan<T> c) { }

	[Extension]
	public static RefLinqEnumerable<T, Where`3<T, PureValueDelegate`2<T, Boolean>, TPrevious>> Where(RefLinqEnumerable<T, TPrevious> prev, Func<T, Boolean> pred) { }

	[Extension]
	public static RefLinqEnumerable<T, Where`3<T, CapturingValueDelegate`3<T, TCapture, Boolean>, TPrevious>> Where(RefLinqEnumerable<T, TPrevious> prev, Func<T, TCapture, Boolean> pred, TCapture capture) { }

	[Extension]
	public static RefLinqEnumerable<T, Where`3<T, TDelegate, TPrevious>> Where(RefLinqEnumerable<T, TPrevious> prev, TDelegate pred) { }

	[Extension]
	[NullableContext(0)]
	public static RefLinqEnumerable<ValueTuple`2<T1, T2>, Zip`4<T1, T2, TEnumerator1, TEnumerator2>> Zip(RefLinqEnumerable<T1, TEnumerator1> seq1, RefLinqEnumerable<T2, TEnumerator2> seq2) { }

}

