namespace Doozy.Runtime.UIManager.Triggers.Internal;

public abstract class BaseValueTrigger : MonoBehaviour
{
	internal enum TriggerWhenValueIs
	{
		EqualTo = 0,
		LessThan = 1,
		LessThanOrEqualTo = 2,
		GreaterThanOrEqualTo = 3,
		GreaterThan = 4,
	}

	private const float TOLERANCE = 0,0001; //Field offset: 0x0
	[SerializeField]
	protected Tbehaviour Target; //Field offset: 0x0
	[SerializeField]
	protected TriggerWhenValueIs<Tbehaviour> TriggerMode; //Field offset: 0x0
	[SerializeField]
	protected float TriggerValue; //Field offset: 0x0
	public ModyEvent OnTrigger; //Field offset: 0x0
	public bool TriggerOnExactValueMatch; //Field offset: 0x0
	public bool TriggerOnIncrement; //Field offset: 0x0
	public bool TriggerOnDecrement; //Field offset: 0x0
	[CompilerGenerated]
	private bool <triggered>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <previousValue>k__BackingField; //Field offset: 0x0

	private float previousValue
	{
		[CompilerGenerated]
		private get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public Tbehaviour target
	{
		 get { } //Length: 330
	}

	private bool triggered
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TriggerWhenValueIs<Tbehaviour> triggerMode
	{
		 get { } //Length: 4
		 set { } //Length: 20
	}

	public float triggerValue
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	protected abstract float value
	{
		 get { } //Length: 0
	}

	protected BaseValueTrigger`1() { }

	[CompilerGenerated]
	private float get_previousValue() { }

	public Tbehaviour get_target() { }

	[CompilerGenerated]
	private bool get_triggered() { }

	public TriggerWhenValueIs<Tbehaviour> get_triggerMode() { }

	public float get_triggerValue() { }

	protected abstract float get_value() { }

	protected void LateUpdate() { }

	private void OnEnable() { }

	private void OnValueChanged(float oldValue, float newValue) { }

	protected override void Reset() { }

	protected override void ResetTrigger() { }

	[CompilerGenerated]
	private void set_previousValue(float value) { }

	[CompilerGenerated]
	private void set_triggered(bool value) { }

	public void set_triggerMode(TriggerWhenValueIs<Tbehaviour> value) { }

	public void set_triggerValue(float value) { }

	public override void Trigger() { }

}

