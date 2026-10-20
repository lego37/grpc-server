namespace Doozy.Runtime.Bindy;

public interface IValueConverterFactory
{

	public bool CanCreate(Type sourceType, Type targetType) { }

	public IValueConverter Create(Type sourceType, Type targetType) { }

}

