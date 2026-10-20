namespace Doozy.Runtime.Bindy;

public static class ConverterRegistry
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Type converterType; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal bool <ContainsConverter>b__0(IValueConverter converter) { }

	}

	private static readonly List<IValueConverter> Converters; //Field offset: 0x0
	private static readonly List<IValueConverterFactory> Factories; //Field offset: 0x8
	private static bool s_initialized; //Field offset: 0x10

	private static ConverterRegistry() { }

	public static void AddConverter(IValueConverter converter) { }

	public static void AddFactory(IValueConverterFactory factory) { }

	public static bool ContainsConverter(Type converterType) { }

	public static IValueConverter GetConverter(Type sourceType, Type targetType) { }

	public static void Initialize() { }

	private static void LoadBuiltInConverters() { }

	[ExecuteOnReload]
	private static void OnReload() { }

	public static ValueTuple<Boolean, IValueConverter> TryGetConverter(Type sourceType, Type targetType) { }

}

