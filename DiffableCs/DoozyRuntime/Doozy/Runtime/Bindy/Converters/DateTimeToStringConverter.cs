namespace Doozy.Runtime.Bindy.Converters;

public class DateTimeToStringConverter : IValueConverter
{
	private readonly string m_Format; //Field offset: 0x10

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

	public DateTimeToStringConverter() { }

	public DateTimeToStringConverter(string format) { }

	public override bool CanConvert(Type source, Type target) { }

	public override object Convert(object value, Type target) { }

	public override bool get_registerToConverterRegistry() { }

	public override Type get_sourceType() { }

	public override Type get_targetType() { }

}

