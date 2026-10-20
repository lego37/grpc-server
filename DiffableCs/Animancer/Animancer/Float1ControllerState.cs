namespace Animancer;

public class Float1ControllerState : ControllerState
{
	internal interface ITransition : ITransition<Float1ControllerState>, ITransition, IHasKey, IPolymorphic
	{

	}

	private ParameterID _ParameterID; //Field offset: 0xB8

	public float Parameter
	{
		 get { } //Length: 208
		 set { } //Length: 224
	}

	public virtual int ParameterCount
	{
		 get { } //Length: 6
	}

	public ParameterID ParameterID
	{
		 get { } //Length: 14
		 set { } //Length: 82
	}

	public Float1ControllerState(RuntimeAnimatorController controller, ParameterID parameter, ActionOnStop[] actionsOnStop) { }

	public Float1ControllerState(RuntimeAnimatorController controller, ParameterID parameter) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	public float get_Parameter() { }

	public virtual int get_ParameterCount() { }

	public ParameterID get_ParameterID() { }

	public virtual int GetParameterHash(int index) { }

	public void set_Parameter(float value) { }

	public void set_ParameterID(ParameterID value) { }

}

