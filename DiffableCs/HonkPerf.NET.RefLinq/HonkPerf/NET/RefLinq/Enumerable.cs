namespace HonkPerf.NET.RefLinq;

public static class Enumerable
{
	internal struct Identity : IValueDelegate<T, T>
	{

		[NullableContext(1)]
		public override T Invoke(T arg) { }

	}

	internal struct Tautology : IValueDelegate<T, Boolean>
	{

		[NullableContext(1)]
		public override bool Invoke(T _) { }

	}


	public static RefLinqEnumerable<Int32, RangeEnumerator> Range(int start, int count) { }

}

