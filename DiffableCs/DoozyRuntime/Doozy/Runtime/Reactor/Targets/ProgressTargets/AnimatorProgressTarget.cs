namespace Doozy.Runtime.Reactor.Targets.ProgressTargets;

[AddComponentMenu("Reactor/Targets/Animator Progress Target")]
public class AnimatorProgressTarget : MetaProgressTarget<Animator>
{
	[SerializeField]
	private string ParameterName; //Field offset: 0x30

	public string parameterName
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public AnimatorProgressTarget() { }

	public string get_parameterName() { }

	public void set_parameterName(string value) { }

	public virtual void UpdateTarget(Progressor progressor) { }

	public virtual void UpdateTarget(ProgressorGroup progressorGroup) { }

}

