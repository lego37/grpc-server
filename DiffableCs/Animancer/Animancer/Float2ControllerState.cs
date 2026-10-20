namespace Animancer;

public class Float2ControllerState : ControllerState
{
	internal interface ITransition : ITransition<Float2ControllerState>, ITransition, IHasKey, IPolymorphic
	{

	}

	private ParameterID _ParameterXID; //Field offset: 0xB8
	private ParameterID _ParameterYID; //Field offset: 0xC8

	public Vector2 Parameter
	{
		 get { } //Length: 439
		 set { } //Length: 432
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

	public Float2ControllerState(RuntimeAnimatorController controller, ParameterID parameterX, ParameterID parameterY, ActionOnStop[] actionsOnStop) { }

	public Float2ControllerState(RuntimeAnimatorController controller, ParameterID parameterX, ParameterID parameterY) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	public Vector2 get_Parameter() { }

	public virtual int get_ParameterCount() { }

	public float get_ParameterX() { }

	public ParameterID get_ParameterXID() { }

	public float get_ParameterY() { }

	public ParameterID get_ParameterYID() { }

	public virtual int GetParameterHash(int index) { }

	public void set_Parameter(Vector2 value) { }

	public void set_ParameterX(float value) { }

	public void set_ParameterXID(ParameterID value) { }

	public void set_ParameterY(float value) { }

	public void set_ParameterYID(ParameterID value) { }

}

