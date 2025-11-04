namespace Doozy.Runtime.Bindy;

public class ValueConverterAdapter : IValueConverterFactory
{
	private readonly IValueConverter m_Converter; //Field offset: 0x10

	public ValueConverterAdapter(IValueConverter converter) { }

	public override bool CanCreate(Type sourceType, Type targetType) { }

	public override IValueConverter Create(Type sourceType, Type targetType) { }

}

