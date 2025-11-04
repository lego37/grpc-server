namespace Doozy.Runtime.Bindy;

public interface IValueConverter
{

	public bool registerToConverterRegistry
	{
		 get { } //Length: 0
	}

	public Type sourceType
	{
		 get { } //Length: 0
	}

	public Type targetType
	{
		 get { } //Length: 0
	}

	public bool CanConvert(Type source, Type target) { }

	public object Convert(object value, Type target) { }

	public bool get_registerToConverterRegistry() { }

	public Type get_sourceType() { }

	public Type get_targetType() { }

}

