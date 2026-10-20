namespace Steamworks;

public struct Controller
{
	internal InputHandle_t Handle; //Field offset: 0x0

	public string ActionSet
	{
		 set { } //Length: 266
	}

	public ulong Id
	{
		 get { } //Length: 4
	}

	public InputType InputType
	{
		 get { } //Length: 215
	}

	internal Controller(InputHandle_t inputHandle_t) { }

	public void ActivateLayer(string layer) { }

	public void ClearLayers() { }

	public void DeactivateLayer(string layer) { }

	public virtual bool Equals(object p) { }

	public bool Equals(Controller p) { }

	public ulong get_Id() { }

	public InputType get_InputType() { }

	public AnalogState GetAnalogState(string actionName) { }

	public DigitalState GetDigitalState(string actionName) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Controller a, Controller b) { }

	public static bool op_Inequality(Controller a, Controller b) { }

	public void set_ActionSet(string value) { }

	public virtual string ToString() { }

}

