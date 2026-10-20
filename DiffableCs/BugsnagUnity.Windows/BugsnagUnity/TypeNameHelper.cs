namespace BugsnagUnity;

internal class TypeNameHelper
{
	private struct DisplayNameOptions
	{
		[CompilerGenerated]
		private readonly bool <FullName>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly bool <IncludeGenericParameterNames>k__BackingField; //Field offset: 0x1

		public bool FullName
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
		}

		public bool IncludeGenericParameterNames
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
		}

		public DisplayNameOptions(bool fullName, bool includeGenericParameterNames) { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_FullName() { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_IncludeGenericParameterNames() { }

	}

	private static readonly Dictionary<Type, String> _builtInTypeNames; //Field offset: 0x0

	private static TypeNameHelper() { }

	public TypeNameHelper() { }

	public static string GetTypeDisplayName(object item, bool fullName = true) { }

	public static string GetTypeDisplayName(Type type, bool fullName = true, bool includeGenericParameterNames = false) { }

	private static void ProcessArrayType(StringBuilder builder, Type type, DisplayNameOptions options) { }

	private static void ProcessGenericType(StringBuilder builder, Type type, Type[] genericArguments, int length, DisplayNameOptions options) { }

	private static void ProcessType(StringBuilder builder, Type type, DisplayNameOptions options) { }

}

