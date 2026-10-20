namespace Uncapped.Extensions;

[Extension]
public static class RefLinqExtensions
{
	[CompilerGenerated]
	private sealed class <>c__1
	{
		public static readonly <>c__1<T, TPrevious, NewType> <>9; //Field offset: 0x0
		public static Func<T, Boolean> <>9__1_0; //Field offset: 0x0
		public static Func<T, NewType> <>9__1_1; //Field offset: 0x0

		private static <>c__1`3() { }

		public <>c__1`3() { }

		internal bool <OfType>b__1_0(T val) { }

		internal NewType <OfType>b__1_1(T value) { }

	}


	[Extension]
	public static T FirstOrDefault(RefLinqEnumerable<T, TEnumerator> seq, Func<T, Boolean> pred) { }

	[Extension]
	public static RefLinqEnumerable<NewType, Select`4<T, NewType, PureValueDelegate`2<T, NewType>, Where`3<T, PureValueDelegate`2<T, Boolean>, TPrevious>>> OfType(RefLinqEnumerable<T, TPrevious> seq, RefLinqOfTypeParam<NewType> _) { }

}

