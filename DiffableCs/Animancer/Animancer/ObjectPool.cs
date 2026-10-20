namespace Animancer;

[Extension]
public static class ObjectPool
{
	internal static class Disposable
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Action<GUIContent> <>9__3_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal void <AcquireContent>b__3_0(GUIContent c) { }

		}

		[CompilerGenerated]
		private sealed class <>c__1
		{
			public static readonly <>c__1<T> <>9; //Field offset: 0x0
			public static Action<List`1<T>> <>9__1_0; //Field offset: 0x0

			private static <>c__1`1() { }

			public <>c__1`1() { }

			internal void <AcquireList>b__1_0(List<T> l) { }

		}

		[CompilerGenerated]
		private sealed class <>c__2
		{
			public static readonly <>c__2<T> <>9; //Field offset: 0x0
			public static Action<HashSet`1<T>> <>9__2_0; //Field offset: 0x0

			private static <>c__2`1() { }

			public <>c__2`1() { }

			internal void <AcquireSet>b__2_0(HashSet<T> s) { }

		}


		public static Disposable<T> Acquire(out T item) { }

		public static Disposable<GUIContent> AcquireContent(out GUIContent content, string text = null, string tooltip = null, bool narrowText = true) { }

		public static Disposable<List<T>> AcquireList(out List<T>& list) { }

		public static Disposable<HashSet<T>> AcquireSet(out HashSet<T>& set) { }

	}

	public const string NotClearError = " They must be cleared before being released to the pool and not modified after that."; //Field offset: 0x0

	public static T Acquire() { }

	public static void Acquire(out T item) { }

	public static void Acquire(out List<T>& list) { }

	public static void Acquire(out HashSet<T>& set) { }

	public static List<T> AcquireList() { }

	public static HashSet<T> AcquireSet() { }

	public static StringBuilder AcquireStringBuilder() { }

	public static void Release(T item) { }

	public static void Release(ref T item) { }

	public static void Release(List<T> list) { }

	public static void Release(ref List<T>& list) { }

	public static void Release(HashSet<T> set) { }

	public static void Release(ref HashSet<T>& set) { }

	public static void Release(StringBuilder builder) { }

	[Extension]
	public static string ReleaseToString(StringBuilder builder) { }

}

