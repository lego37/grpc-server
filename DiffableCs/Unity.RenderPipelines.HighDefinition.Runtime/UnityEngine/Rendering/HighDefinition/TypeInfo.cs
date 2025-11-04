namespace UnityEngine.Rendering.HighDefinition;

internal static class TypeInfo
{
	private struct EnumInfoJITCache
	{
		public static readonly TEnum[] values; //Field offset: 0x0
		public static readonly String[] names; //Field offset: 0x0
		public static readonly int length; //Field offset: 0x0

		private static EnumInfoJITCache`1() { }

	}


	public static TEnum GetEnumLastValue() { }

	public static int GetEnumLength() { }

	public static String[] GetEnumNames() { }

	public static TEnum[] GetEnumValues() { }

}

