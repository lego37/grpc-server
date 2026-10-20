namespace Uncapped;

public abstract class RandomConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<T, Int32> <>9__2_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <CreateSelector>b__2_0(T x) { }

	}

	public RandomStyle DefaultRandomStyle; //Field offset: 0x0
	[FormerlySerializedAs("DontRepeatLastNClips")]
	public int DontRepeatLastNPicks; //Field offset: 0x0

	public abstract T[] ElementList
	{
		 get { } //Length: 0
	}

	protected RandomConfig`1() { }

	public GenericRandomSelector<T> CreateSelector(string debugName) { }

	public abstract T[] get_ElementList() { }

}

