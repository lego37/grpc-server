namespace HonkPerf.NET.RefLinq;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class ActiveLinqExtensions
{
	[NullableContext(0)]
	private struct MaxByDelegate : IValueDelegate<T, T, T>
	{
		[Nullable(1)]
		private TDelegate func; //Field offset: 0x0

		[NullableContext(1)]
		public MaxByDelegate`3(TDelegate func) { }

		[NullableContext(1)]
		public override T Invoke(T a, T b) { }

	}

	[NullableContext(0)]
	private struct MaxDelegate : IValueDelegate<T, T, T>
	{

		public override T Invoke(T a, T b) { }

	}

	[NullableContext(0)]
	private struct MinByDelegate : IValueDelegate<T, T, T>
	{
		[Nullable(1)]
		private TDelegate func; //Field offset: 0x0

		[NullableContext(1)]
		public MinByDelegate`3(TDelegate func) { }

		[NullableContext(1)]
		public override T Invoke(T a, T b) { }

	}

	[NullableContext(0)]
	private struct MinDelegate : IValueDelegate<T, T, T>
	{

		public override T Invoke(T a, T b) { }

	}

	[NullableContext(0)]
	private struct MultiplyDelegate : IValueDelegate<T, T, T>
	{

		public override T Invoke(T a, T b) { }

	}

	[NullableContext(0)]
	private struct SumDelegate : IValueDelegate<T, T, T>
	{

		public override T Invoke(T a, T b) { }

	}


	[Extension]
	public static TAccumulate Aggregate(RefLinqEnumerable<T, TPrevious> prev, TAccumulate acc, TDelegate agg) { }

	[Extension]
	public static TAccumulate Aggregate(RefLinqEnumerable<T, TPrevious> prev, TAccumulate acc, Func<TAccumulate, T, TAccumulate> agg) { }

	[Extension]
	public static TAccumulate Aggregate(RefLinqEnumerable<T, TPrevious> prev, TAccumulate acc, Func<TAccumulate, T, TCapture, TAccumulate> agg, TCapture capture) { }

	[Extension]
	public static T Aggregate(RefLinqEnumerable<T, TPrevious> prev, TDelegate agg) { }

	[Extension]
	public static T Aggregate(RefLinqEnumerable<T, TPrevious> prev, Func<T, T, T> agg) { }

	[Extension]
	public static T Aggregate(RefLinqEnumerable<T, TPrevious> prev, Func<T, T, TCapture, T> agg, TCapture capture) { }

	[Extension]
	public static bool All(RefLinqEnumerable<T, TEnumerator> seq, Func<T, Boolean> pred) { }

	[Extension]
	public static bool All(RefLinqEnumerable<T, TEnumerator> seq, Func<T, TCapture, Boolean> pred, TCapture capture) { }

	[Extension]
	public static bool All(RefLinqEnumerable<T, TEnumerator> seq, TDelegate pred) { }

	[Extension]
	[NullableContext(0)]
	public static bool Any(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static bool Any(RefLinqEnumerable<T, TEnumerator> seq, TDelegate pred) { }

	[Extension]
	public static bool Any(RefLinqEnumerable<T, TEnumerator> seq, Func<T, Boolean> pred) { }

	[Extension]
	public static bool Any(RefLinqEnumerable<T, TEnumerator> seq, Func<T, TCapture, Boolean> pred, TCapture capture) { }

	[Extension]
	public static RefLinqEnumerable<T, Append`2<T, TPrevious>> Append(RefLinqEnumerable<T, TPrevious> prev, T toAppend) { }

	[Extension]
	[NullableContext(0)]
	public static T Average(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static bool Contains(RefLinqEnumerable<T, TEnumerator> seq, T toFind) { }

	[Extension]
	public static int Count(RefLinqEnumerable<T, TEnumerator> seq, Func<T, TCapture, Boolean> pred, TCapture capture) { }

	[Extension]
	public static int Count(RefLinqEnumerable<T, TEnumerator> seq, Func<T, Boolean> pred) { }

	[Extension]
	[NullableContext(0)]
	public static int Count(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static int Count(RefLinqEnumerable<T, TEnumerator> seq, TDelegate pred) { }

	[Extension]
	public static T First(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static T FirstOrDefault(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static T Last(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static T LastOrDefault(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	[NullableContext(0)]
	public static T Max(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static T MaxBy(RefLinqEnumerable<T, TEnumerator> seq, Func<T, TCapture, TBy> func, TCapture capture) { }

	[Extension]
	[NullableContext(0)]
	public static T MaxBy(RefLinqEnumerable<T, TEnumerator> seq, Func<T, TBy> func) { }

	[Extension]
	[NullableContext(0)]
	public static T MaxBy(RefLinqEnumerable<T, TEnumerator> seq, TDelegate func) { }

	[Extension]
	[NullableContext(0)]
	public static T Min(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	[NullableContext(0)]
	public static T MinBy(RefLinqEnumerable<T, TEnumerator> seq, TDelegate func) { }

	[Extension]
	[NullableContext(0)]
	public static T MinBy(RefLinqEnumerable<T, TEnumerator> seq, Func<T, TBy> func) { }

	[Extension]
	public static T MinBy(RefLinqEnumerable<T, TEnumerator> seq, Func<T, TCapture, TBy> func, TCapture capture) { }

	[Extension]
	[NullableContext(0)]
	public static T Multiply(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static RefLinqEnumerable<T, Prepend`2<T, TPrevious>> Prepend(RefLinqEnumerable<T, TPrevious> prev, T toPrepend) { }

	[Extension]
	public static T Single(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	public static T SingleOrDefault(RefLinqEnumerable<T, TEnumerator> seq) { }

	[Extension]
	[NullableContext(0)]
	public static T Sum(RefLinqEnumerable<T, TEnumerator> seq) { }

}

