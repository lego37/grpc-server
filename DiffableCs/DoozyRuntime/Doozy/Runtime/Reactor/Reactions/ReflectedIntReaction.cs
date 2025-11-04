namespace Doozy.Runtime.Reactor.Reactions;

public class ReflectedIntReaction : IntReaction
{
	[CompilerGenerated]
	private ReflectedInt <valueTarget>k__BackingField; //Field offset: 0x130
	[SerializeField]
	private bool Enabled; //Field offset: 0x138
	[SerializeField]
	private int StartValue; //Field offset: 0x13C
	[SerializeField]
	private ReferenceValue FromReferenceValue; //Field offset: 0x140
	[SerializeField]
	private ReferenceValue ToReferenceValue; //Field offset: 0x144
	[SerializeField]
	private int FromCustomValue; //Field offset: 0x148
	[SerializeField]
	private int ToCustomValue; //Field offset: 0x14C
	[SerializeField]
	private int FromOffset; //Field offset: 0x150
	[SerializeField]
	private int ToOffset; //Field offset: 0x154

	public int currentReflectedValue
	{
		 get { } //Length: 90
		 set { } //Length: 104
	}

	public bool enabled
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public int fromCustomValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public int fromOffset
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public ReferenceValue fromReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public int startValue
	{
		 get { } //Length: 7
		 set { } //Length: 32
	}

	public int toCustomValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public int toOffset
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public ReferenceValue toReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public private ReflectedInt valueTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ReflectedIntReaction() { }

	[CompilerGenerated]
	private int <SetTarget>b__40_0() { }

	[CompilerGenerated]
	private void <SetTarget>b__40_1(int value) { }

	public int get_currentReflectedValue() { }

	public bool get_enabled() { }

	public int get_fromCustomValue() { }

	public int get_fromOffset() { }

	public ReferenceValue get_fromReferenceValue() { }

	public int get_startValue() { }

	public int get_toCustomValue() { }

	public int get_toOffset() { }

	public ReferenceValue get_toReferenceValue() { }

	[CompilerGenerated]
	public ReflectedInt get_valueTarget() { }

	private int GetValue(ReferenceValue referenceValue, int offset, int customValue) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void Reset() { }

	public void set_currentReflectedValue(int value) { }

	public void set_enabled(bool value) { }

	public void set_fromCustomValue(int value) { }

	public void set_fromOffset(int value) { }

	public void set_fromReferenceValue(ReferenceValue value) { }

	public void set_startValue(int value) { }

	public void set_toCustomValue(int value) { }

	public void set_toOffset(int value) { }

	public void set_toReferenceValue(ReferenceValue value) { }

	[CompilerGenerated]
	private void set_valueTarget(ReflectedInt value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public ReflectedIntReaction SetTarget(ReflectedInt target) { }

	public void UpdateValues() { }

}

