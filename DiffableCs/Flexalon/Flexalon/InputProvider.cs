namespace Flexalon;

public interface InputProvider
{

	public bool Active
	{
		 get { } //Length: 0
	}

	public GameObject ExternalFocusedObject
	{
		 get { } //Length: 0
	}

	public InputMode InputMode
	{
		 get { } //Length: 0
	}

	public Ray Ray
	{
		 get { } //Length: 0
	}

	public Vector3 UIPointer
	{
		 get { } //Length: 0
	}

	public bool get_Active() { }

	public GameObject get_ExternalFocusedObject() { }

	public InputMode get_InputMode() { }

	public Ray get_Ray() { }

	public Vector3 get_UIPointer() { }

}

