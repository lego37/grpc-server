namespace UnityEngine.Rendering.HighDefinition;

public struct MigrationDescription
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TVersion, TTarget> <>9; //Field offset: 0x0
		public static Comparison<MigrationStep`2<TVersion, TTarget>> <>9__1_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__1_0(MigrationStep<TVersion, TTarget> l, MigrationStep<TVersion, TTarget> r) { }

	}

	private readonly MigrationStep<TVersion, TTarget>[] Steps; //Field offset: 0x0

	public MigrationDescription`2(MigrationStep<TVersion, TTarget>[] steps) { }

	private static int Compare(TVersion l, TVersion r) { }

	private static bool Equals(TVersion l, TVersion r) { }

	public void ExecuteStep(TTarget target, TVersion stepVersion) { }

	private bool IsLastVersionOrAbove(TVersion target) { }

	public bool Migrate(TTarget target) { }

}

