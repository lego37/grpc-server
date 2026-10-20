namespace BugsnagUnity.Payload;

internal class Method
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, String> <>9__2_1; //Field offset: 0x8
		public static Func<ParameterInfo, String> <>9__2_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <DisplayName>b__2_0(ParameterInfo p) { }

		internal string <DisplayName>b__2_1(Type arg) { }

	}

	private readonly MethodBase _methodBase; //Field offset: 0x10

	internal Method(MethodBase methodBase) { }

	internal string DisplayName() { }

}

