namespace Doozy.Runtime.Reactor.Reactions;

public class ReflectedFloatReaction : FloatReaction
{
	[CompilerGenerated]
	private ReflectedFloat <valueTarget>k__BackingField; //Field offset: 0x130
	[SerializeField]
	private bool Enabled; //Field offset: 0x138
	[SerializeField]
	private float StartValue; //Field offset: 0x13C
	[SerializeField]
	private ReferenceValue FromReferenceValue; //Field offset: 0x140
	[SerializeField]
	private ReferenceValue ToReferenceValue; //Field offset: 0x144
	[SerializeField]
	private float FromCustomValue; //Field offset: 0x148
	[SerializeField]
	private float ToCustomValue; //Field offset: 0x14C
	[SerializeField]
	private float FromOffset; //Field offset: 0x150
	[SerializeField]
	private float ToOffset; //Field offset: 0x154

	public float currentReflectedValue
	{
		 get { } //Length: 90
		 set { } //Length: 107
	}

	public bool enabled
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float fromCustomValue
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public float fromOffset
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public ReferenceValue fromReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public float startValue
	{
		 get { } //Length: 9
		 set { } //Length: 34
	}

	public float toCustomValue
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public float toOffset
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public ReferenceValue toReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public private ReflectedFloat valueTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ReflectedFloatReaction() { }

	[CompilerGenerated]
	private float <SetTarget>b__40_0() { }

	[CompilerGenerated]
	private void <SetTarget>b__40_1(float value) { }

	public float get_currentReflectedValue() { }

	public bool get_enabled() { }

	public float get_fromCustomValue() { }

	public float get_fromOffset() { }

	public ReferenceValue get_fromReferenceValue() { }

	public float get_startValue() { }

	public float get_toCustomValue() { }

	public float get_toOffset() { }

	public ReferenceValue get_toReferenceValue() { }

	[CompilerGenerated]
	public ReflectedFloat get_valueTarget() { }

	private float GetValue(ReferenceValue referenceValue, float offset, float customValue) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void Reset() { }

	public void set_currentReflectedValue(float value) { }

	public void set_enabled(bool value) { }

	public void set_fromCustomValue(float value) { }

	public void set_fromOffset(float value) { }

	public void set_fromReferenceValue(ReferenceValue value) { }

	public void set_startValue(float value) { }

	public void set_toCustomValue(float value) { }

	public void set_toOffset(float value) { }

	public void set_toReferenceValue(ReferenceValue value) { }

	[CompilerGenerated]
	private void set_valueTarget(ReflectedFloat value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public ReflectedFloatReaction SetTarget(ReflectedFloat target) { }

	public void UpdateValues() { }

}

