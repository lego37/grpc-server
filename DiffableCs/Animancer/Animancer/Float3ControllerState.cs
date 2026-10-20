namespace Animancer;

public class Float3ControllerState : ControllerState
{
	internal interface ITransition : ITransition<Float3ControllerState>, ITransition, IHasKey, IPolymorphic
	{

	}

	private ParameterID _ParameterXID; //Field offset: 0xB8
	private ParameterID _ParameterYID; //Field offset: 0xC8
	private ParameterID _ParameterZID; //Field offset: 0xD8

	public Vector3 Parameter
	{
		 get { } //Length: 671
		 set { } //Length: 640
	}

	public virtual int ParameterCount
	{
		 get { } //Length: 6
	}

	public float ParameterX
	{
		 get { } //Length: 208
		 set { } //Length: 224
	}

	public ParameterID ParameterXID
	{
		 get { } //Length: 14
		 set { } //Length: 82
	}

	public float ParameterY
	{
		 get { } //Length: 208
		 set { } //Length: 224
	}

	public ParameterID ParameterYID
	{
		 get { } //Length: 14
		 set { } //Length: 82
	}

	public float ParameterZ
	{
		 get { } //Length: 208
		 set { } //Length: 224
	}

	public ParameterID ParameterZID
	{
		 get { } //Length: 14
		 set { } //Length: 82
	}

	public Float3ControllerState(RuntimeAnimatorController controller, ParameterID parameterX, ParameterID parameterY, ParameterID parameterZ) { }

	public Float3ControllerState(RuntimeAnimatorController controller, ParameterID parameterX, ParameterID parameterY, ParameterID parameterZ, ActionOnStop[] actionsOnStop) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	public Vector3 get_Parameter() { }

	public virtual int get_ParameterCount() { }

	public float get_ParameterX() { }

	public ParameterID get_ParameterXID() { }

	public float get_ParameterY() { }

	public ParameterID get_ParameterYID() { }

	public float get_ParameterZ() { }

	public ParameterID get_ParameterZID() { }

	public virtual int GetParameterHash(int index) { }

	public void set_Parameter(Vector3 value) { }

	public void set_ParameterX(float value) { }

	public void set_ParameterXID(ParameterID value) { }

	public void set_ParameterY(float value) { }

	public void set_ParameterYID(ParameterID value) { }

	public void set_ParameterZ(float value) { }

	public void set_ParameterZID(ParameterID value) { }

}

