namespace Doozy.Runtime.Common.Utils;

public static class TypeUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Assembly, IEnumerable`1<Type>> <>9__2_0; //Field offset: 0x8
		public static Func<Assembly, Type, <>f__AnonymousType0`2<Assembly, Type>> <>9__2_1; //Field offset: 0x10
		public static Func<<>f__AnonymousType0`2<Assembly, Type>, Type> <>9__2_4; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Type> <GetDerivedTypesOfType>b__2_0(Assembly domainAssembly) { }

		internal <>f__AnonymousType0<Assembly, Type> <GetDerivedTypesOfType>b__2_1(Assembly domainAssembly, Type assemblyType) { }

		internal Type <GetDerivedTypesOfType>b__2_4(<>f__AnonymousType0<Assembly, Type> <>h__TransparentIdentifier0) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Type type; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <GetDerivedTypesOfType>b__2(<>f__AnonymousType0<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal bool <GetDerivedTypesOfType>b__3(<>f__AnonymousType0<Assembly, Type> <>h__TransparentIdentifier0) { }

	}


	public static T CastObject(object input) { }

	public static T ConvertObject(object input) { }

	public static IEnumerable<Type> GetDerivedTypesOfType(Type type) { }

}

