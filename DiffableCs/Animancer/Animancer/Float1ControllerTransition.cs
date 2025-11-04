namespace Animancer;

public class Float1ControllerTransition : ControllerTransition<Float1ControllerState>, ITransition, ITransition<Float1ControllerState>, ITransition, IHasKey, IPolymorphic, ICopyable<Float1ControllerTransition>
{
	[SerializeField]
	private string _ParameterName; //Field offset: 0x48

	public string ParameterName
	{
		 get { } //Length: 5
	}

	public Float1ControllerTransition() { }

	public Float1ControllerTransition(RuntimeAnimatorController controller, string parameterName) { }

	public override void CopyFrom(Float1ControllerTransition copyFrom) { }

	public virtual Float1ControllerState CreateState() { }

	public string get_ParameterName() { }

}

