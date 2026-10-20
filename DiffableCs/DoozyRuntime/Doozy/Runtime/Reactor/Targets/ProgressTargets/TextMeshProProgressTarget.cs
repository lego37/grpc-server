namespace Doozy.Runtime.Reactor.Targets.ProgressTargets;

[AddComponentMenu("Reactor/Targets/TextMeshPro Progress Target")]
public class TextMeshProProgressTarget : MetaProgressTarget<TMP_Text>
{
	[SerializeField]
	private bool WholeNumbers; //Field offset: 0x30
	[SerializeField]
	private bool UseMultiplier; //Field offset: 0x31
	[SerializeField]
	private float Multiplier; //Field offset: 0x34
	[SerializeField]
	private string Prefix; //Field offset: 0x38
	[SerializeField]
	private string Suffix; //Field offset: 0x40
	private bool m_Initialized; //Field offset: 0x48
	private float m_TargetValue; //Field offset: 0x4C
	private StringBuilder m_StringBuilder; //Field offset: 0x50

	public float multiplier
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public string prefix
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string suffix
	{
		 get { } //Length: 5
		 set { } //Length: 82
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

	public TextMeshProProgressTarget() { }

	public float get_multiplier() { }

	public string get_prefix() { }

	public string get_suffix() { }

	public bool get_useMultiplier() { }

	public bool get_wholeNumbers() { }

	private void Init() { }

	public void set_multiplier(float value) { }

	public void set_prefix(string value) { }

	public void set_suffix(string value) { }

	public void set_useMultiplier(bool value) { }

	public void set_wholeNumbers(bool value) { }

	public virtual void UpdateTarget(Progressor progressor) { }

	public virtual void UpdateTarget(ProgressorGroup progressorGroup) { }

}

