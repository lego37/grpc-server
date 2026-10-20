namespace Doozy.Runtime.Bindy;

public interface IBindable
{

	public Bind bind
	{
		 get { } //Length: 0
	}

	public Guid guid
	{
		 get { } //Length: 0
	}

	public Bind get_bind() { }

	public Guid get_guid() { }

	public object GetValue() { }

	public void SetValue(object newValue) { }

	public void SetValueWithoutNotify(object newValue) { }

}

