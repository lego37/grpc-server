namespace Animancer;

public class Float2ControllerTransition : ControllerTransition<Float2ControllerState>, ITransition, ITransition<Float2ControllerState>, ITransition, IHasKey, IPolymorphic, ICopyable<Float2ControllerTransition>
{
	[SerializeField]
	private string _ParameterNameX; //Field offset: 0x48
	[SerializeField]
	private string _ParameterNameY; //Field offset: 0x50

	public string ParameterNameX
	{
		 get { } //Length: 5
	}

	public string ParameterNameY
	{
		 get { } //Length: 5
	}

	public Float2ControllerTransition() { }

	public Float2ControllerTransition(RuntimeAnimatorController controller, string parameterNameX, string parameterNameY) { }

	public override void CopyFrom(Float2ControllerTransition copyFrom) { }

	public virtual Float2ControllerState CreateState() { }

	public string get_ParameterNameX() { }

	public string get_ParameterNameY() { }

}

