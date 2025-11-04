namespace Doozy.Runtime.Reactor.Targets.ProgressTargets;

[AddComponentMenu("Reactor/Targets/UnityEvent Progress Target")]
public class UnityEventProgressTarget : MetaProgressTarget<FloatEvent>
{
	[SerializeField]
	private bool WholeNumbers; //Field offset: 0x30
	[SerializeField]
	private bool UseMultiplier; //Field offset: 0x31
	[SerializeField]
	private float Multiplier; //Field offset: 0x34
	private float m_TargetValue; //Field offset: 0x38

	public float multiplier
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public bool useMultiplier
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool wholeNumbers
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public UnityEventProgressTarget() { }

	public float get_multiplier() { }

	public bool get_useMultiplier() { }

	public bool get_wholeNumbers() { }

	public void set_multiplier(float value) { }

	public void set_useMultiplier(bool value) { }

	public void set_wholeNumbers(bool value) { }

	public virtual void UpdateTarget(Progressor progressor) { }

	public virtual void UpdateTarget(ProgressorGroup progressorGroup) { }

}

