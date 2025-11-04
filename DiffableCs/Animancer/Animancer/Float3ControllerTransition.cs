namespace Animancer;

public class Float3ControllerTransition : ControllerTransition<Float3ControllerState>, ITransition, ITransition<Float3ControllerState>, ITransition, IHasKey, IPolymorphic, ICopyable<Float3ControllerTransition>
{
	[SerializeField]
	private string _ParameterNameX; //Field offset: 0x48
	[SerializeField]
	private string _ParameterNameY; //Field offset: 0x50
	[SerializeField]
	private string _ParameterNameZ; //Field offset: 0x58

	public string ParameterNameX
	{
		 get { } //Length: 5
	}

	public string ParameterNameY
	{
		 get { } //Length: 5
	}

	public string ParameterNameZ
	{
		 get { } //Length: 5
	}

	public Float3ControllerTransition() { }

	public Float3ControllerTransition(RuntimeAnimatorController controller, string parameterNameX, string parameterNameY, string parameterNameZ) { }

	public override void CopyFrom(Float3ControllerTransition copyFrom) { }

	public virtual Float3ControllerState CreateState() { }

	public string get_ParameterNameX() { }

	public string get_ParameterNameY() { }

	public string get_ParameterNameZ() { }

}

