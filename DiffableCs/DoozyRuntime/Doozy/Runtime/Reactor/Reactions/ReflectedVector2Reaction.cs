namespace Doozy.Runtime.Reactor.Reactions;

public class ReflectedVector2Reaction : Vector2Reaction
{
	[CompilerGenerated]
	private ReflectedVector2 <valueTarget>k__BackingField; //Field offset: 0x138
	[SerializeField]
	private bool Enabled; //Field offset: 0x140
	[SerializeField]
	private Vector2 StartValue; //Field offset: 0x144
	[SerializeField]
	private ReferenceValue FromReferenceValue; //Field offset: 0x14C
	[SerializeField]
	private ReferenceValue ToReferenceValue; //Field offset: 0x150
	[SerializeField]
	private Vector2 FromCustomValue; //Field offset: 0x154
	[SerializeField]
	private Vector2 ToCustomValue; //Field offset: 0x15C
	[SerializeField]
	private Vector2 FromOffset; //Field offset: 0x164
	[SerializeField]
	private Vector2 ToOffset; //Field offset: 0x16C

	public Vector2 currentReflectedValue
	{
		 get { } //Length: 90
		 set { } //Length: 111
	}

	public bool enabled
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public Vector2 fromCustomValue
	{
		 get { } //Length: 25
		 set { } //Length: 8
	}

	public Vector2 fromOffset
	{
		 get { } //Length: 25
		 set { } //Length: 8
	}

	public ReferenceValue fromReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public Vector2 startValue
	{
		 get { } //Length: 25
		 set { } //Length: 33
	}

	public Vector2 toCustomValue
	{
		 get { } //Length: 25
		 set { } //Length: 8
	}

	public Vector2 toOffset
	{
		 get { } //Length: 25
		 set { } //Length: 8
	}

	public ReferenceValue toReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public private ReflectedVector2 valueTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ReflectedVector2Reaction() { }

	[CompilerGenerated]
	private Vector2 <SetTarget>b__40_0() { }

	[CompilerGenerated]
	private void <SetTarget>b__40_1(Vector2 value) { }

	public Vector2 get_currentReflectedValue() { }

	public bool get_enabled() { }

	public Vector2 get_fromCustomValue() { }

	public Vector2 get_fromOffset() { }

	public ReferenceValue get_fromReferenceValue() { }

	public Vector2 get_startValue() { }

	public Vector2 get_toCustomValue() { }

	public Vector2 get_toOffset() { }

	public ReferenceValue get_toReferenceValue() { }

	[CompilerGenerated]
	public ReflectedVector2 get_valueTarget() { }

	private Vector2 GetValue(ReferenceValue referenceValue, Vector2 offset, Vector2 customValue) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void Reset() { }

	public void set_currentReflectedValue(Vector2 value) { }

	public void set_enabled(bool value) { }

	public void set_fromCustomValue(Vector2 value) { }

	public void set_fromOffset(Vector2 value) { }

	public void set_fromReferenceValue(ReferenceValue value) { }

	public void set_startValue(Vector2 value) { }

	public void set_toCustomValue(Vector2 value) { }

	public void set_toOffset(Vector2 value) { }

	public void set_toReferenceValue(ReferenceValue value) { }

	[CompilerGenerated]
	private void set_valueTarget(ReflectedVector2 value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public ReflectedVector2Reaction SetTarget(ReflectedVector2 target) { }

	public void UpdateValues() { }

}

