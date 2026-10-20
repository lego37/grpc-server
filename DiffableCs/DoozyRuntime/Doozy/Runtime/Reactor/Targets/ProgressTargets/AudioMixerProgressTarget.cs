namespace Doozy.Runtime.Reactor.Targets.ProgressTargets;

[AddComponentMenu("Reactor/Targets/AudioMixer Progress Target")]
public class AudioMixerProgressTarget : MetaProgressTarget<AudioMixer>
{
	private const float MIN_VALUE = 0,0001; //Field offset: 0x0
	private const float MAX_VALUE = 1; //Field offset: 0x0
	[SerializeField]
	private string ExposedParameterName; //Field offset: 0x30
	[SerializeField]
	private bool UseLogarithmicConversion; //Field offset: 0x38

	public string exposedParameterName
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public bool useLogarithmicConversion
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public AudioMixerProgressTarget() { }

	private void Awake() { }

	public string get_exposedParameterName() { }

	public bool get_useLogarithmicConversion() { }

	private static float GetLogarithmicValue(float value) { }

	public void set_exposedParameterName(string value) { }

	public void set_useLogarithmicConversion(bool value) { }

	public virtual void UpdateTarget(Progressor progressor) { }

	public virtual void UpdateTarget(ProgressorGroup progressorGroup) { }

}

