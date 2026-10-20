namespace Doozy.Runtime.Reactor.Reactions;

public class UIRotateReaction : Vector3Reaction
{
	[CompilerGenerated]
	private RectTransform <rectTransform>k__BackingField; //Field offset: 0x148
	[SerializeField]
	private bool Enabled; //Field offset: 0x150
	[SerializeField]
	private Vector3 StartRotation; //Field offset: 0x154
	[SerializeField]
	private ReferenceValue FromReferenceValue; //Field offset: 0x160
	[SerializeField]
	private ReferenceValue ToReferenceValue; //Field offset: 0x164
	[SerializeField]
	private Vector3 FromCustomValue; //Field offset: 0x168
	[SerializeField]
	private Vector3 ToCustomValue; //Field offset: 0x174
	[SerializeField]
	private Vector3 FromOffset; //Field offset: 0x180
	[SerializeField]
	private Vector3 ToOffset; //Field offset: 0x18C

	public Vector3 currentRotation
	{
		 get { } //Length: 240
		 set { } //Length: 305
	}

	public bool enabled
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public Vector3 fromCustomValue
	{
		 get { } //Length: 25
		 set { } //Length: 22
	}

	public Vector3 fromOffset
	{
		 get { } //Length: 25
		 set { } //Length: 22
	}

	public ReferenceValue fromReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public private RectTransform rectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Vector3 startRotation
	{
		 get { } //Length: 25
		 set { } //Length: 47
	}

	public Vector3 toCustomValue
	{
		 get { } //Length: 25
		 set { } //Length: 22
	}

	public Vector3 toOffset
	{
		 get { } //Length: 25
		 set { } //Length: 22
	}

	public ReferenceValue toReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public UIRotateReaction() { }

	[CompilerGenerated]
	private Vector3 <SetTarget>b__40_0() { }

	[CompilerGenerated]
	private void <SetTarget>b__40_1(Vector3 value) { }

	public Vector3 get_currentRotation() { }

	public bool get_enabled() { }

	public Vector3 get_fromCustomValue() { }

	public Vector3 get_fromOffset() { }

	public ReferenceValue get_fromReferenceValue() { }

	[CompilerGenerated]
	public RectTransform get_rectTransform() { }

	public Vector3 get_startRotation() { }

	public Vector3 get_toCustomValue() { }

	public Vector3 get_toOffset() { }

	public ReferenceValue get_toReferenceValue() { }

	private Vector3 GetValue(ReferenceValue referenceValue, Vector3 offset, Vector3 customValue) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void Reset() { }

	public void set_currentRotation(Vector3 value) { }

	public void set_enabled(bool value) { }

	public void set_fromCustomValue(Vector3 value) { }

	public void set_fromOffset(Vector3 value) { }

	public void set_fromReferenceValue(ReferenceValue value) { }

	[CompilerGenerated]
	private void set_rectTransform(RectTransform value) { }

	public void set_startRotation(Vector3 value) { }

	public void set_toCustomValue(Vector3 value) { }

	public void set_toOffset(Vector3 value) { }

	public void set_toReferenceValue(ReferenceValue value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public UIRotateReaction SetTarget(RectTransform target) { }

	public void UpdateValues() { }

}

