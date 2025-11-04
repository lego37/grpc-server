namespace Doozy.Runtime.Common;

public interface IValueChangedEvent
{

	public bool animateChange
	{
		 get { } //Length: 0
	}

	public T newValue
	{
		 get { } //Length: 0
	}

	public T previousValue
	{
		 get { } //Length: 0
	}

	public float timestamp
	{
		 get { } //Length: 0
	}

	public bool used
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_animateChange() { }

	public T get_newValue() { }

	public T get_previousValue() { }

	public float get_timestamp() { }

	public bool get_used() { }

	public void set_used(bool value) { }

}

