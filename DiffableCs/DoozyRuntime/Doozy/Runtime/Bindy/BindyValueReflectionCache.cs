namespace Doozy.Runtime.Bindy;

public static class BindyValueReflectionCache
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Type ofType; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <GetFieldInfos>b__0(FieldInfo f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Type ofType; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal bool <GetPropertyInfos>b__0(PropertyInfo p) { }

	}

	private static readonly Dictionary<ValueTuple`2<IReflect, Type>, FieldInfo[]> CachedFieldInfos; //Field offset: 0x0
	private static readonly Dictionary<ValueTuple`2<IReflect, Type>, PropertyInfo[]> CachedPropertyInfos; //Field offset: 0x8

	private static BindyValueReflectionCache() { }

	[ExecuteOnReload]
	private static void ClearCache() { }

	public static FieldInfo[] GetFieldInfos(IReflect targetType, Type ofType = null) { }

	public static PropertyInfo[] GetPropertyInfos(IReflect targetType, Type ofType = null) { }

}

