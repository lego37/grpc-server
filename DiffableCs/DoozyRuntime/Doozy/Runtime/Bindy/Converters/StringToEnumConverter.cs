namespace Doozy.Runtime.Bindy.Converters;

public class StringToEnumConverter : IValueConverter
{

	public override bool registerToConverterRegistry
	{
		 get { } //Length: 3
	}

	public override Type sourceType
	{
		 get { } //Length: 175
	}

	public override Type targetType
	{
		 get { } //Length: 175
	}

	public StringToEnumConverter() { }

	public override bool CanConvert(Type source, Type target) { }

	public override object Convert(object value, Type target) { }

	public override bool get_registerToConverterRegistry() { }

	public override Type get_sourceType() { }

	public override Type get_targetType() { }

	private static object ParseEnum(Type enumType, object value) { }

}

