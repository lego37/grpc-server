namespace Doozy.Runtime.Reactor.Reactions;

public class UIMoveReaction : Vector3Reaction
{
	[CompilerGenerated]
	private RectTransform <rectTransform>k__BackingField; //Field offset: 0x148
	internal bool UseCustomLocalScale; //Field offset: 0x150
	internal Vector3 CustomFromLocalScale; //Field offset: 0x154
	internal Vector3 CustomToLocalScale; //Field offset: 0x160
	internal bool UseCustomLocalRotation; //Field offset: 0x16C
	internal Vector3 CustomFromLocalRotation; //Field offset: 0x170
	internal Vector3 CustomToLocalRotation; //Field offset: 0x17C
	[SerializeField]
	private bool Enabled; //Field offset: 0x188
	[SerializeField]
	private UIAnimationType AnimationType; //Field offset: 0x18C
	[SerializeField]
	private Vector3 StartPosition; //Field offset: 0x190
	[SerializeField]
	private ReferenceValue FromReferenceValue; //Field offset: 0x19C
	[SerializeField]
	private ReferenceValue ToReferenceValue; //Field offset: 0x1A0
	[SerializeField]
	private Vector3 FromCustomValue; //Field offset: 0x1A4
	[SerializeField]
	private Vector3 ToCustomValue; //Field offset: 0x1B0
	[SerializeField]
	private Vector3 FromOffset; //Field offset: 0x1BC
	[SerializeField]
	private Vector3 ToOffset; //Field offset: 0x1C8
	[SerializeField]
	private MoveDirection FromDirection; //Field offset: 0x1D4
	[SerializeField]
	private MoveDirection ToDirection; //Field offset: 0x1D8

	public UIAnimationType animationType
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public Vector3 currentPosition
	{
		 get { } //Length: 62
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

	public MoveDirection fromDirection
	{
		 get { } //Length: 7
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

	public Vector3 startPosition
	{
		 get { } //Length: 25
		 set { } //Length: 47
	}

	public Vector3 toCustomValue
	{
		 get { } //Length: 25
		 set { } //Length: 22
	}

	public MoveDirection toDirection
	{
		 get { } //Length: 7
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

	public UIMoveReaction() { }

	[CompilerGenerated]
	private Vector3 <SetTarget>b__58_0() { }

	[CompilerGenerated]
	private void <SetTarget>b__58_1(Vector3 value) { }

	public UIAnimationType get_animationType() { }

	public Vector3 get_currentPosition() { }

	public bool get_enabled() { }

	public Vector3 get_fromCustomValue() { }

	public MoveDirection get_fromDirection() { }

	public Vector3 get_fromOffset() { }

	public ReferenceValue get_fromReferenceValue() { }

	[CompilerGenerated]
	public RectTransform get_rectTransform() { }

	public Vector3 get_startPosition() { }

	public Vector3 get_toCustomValue() { }

	public MoveDirection get_toDirection() { }

	public Vector3 get_toOffset() { }

	public ReferenceValue get_toReferenceValue() { }

	private Vector3 GetValue(ReferenceValue referenceValue, Vector3 offset, Vector3 customValue) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void Reset() { }

	public void set_animationType(UIAnimationType value) { }

	public void set_currentPosition(Vector3 value) { }

	public void set_enabled(bool value) { }

	public void set_fromCustomValue(Vector3 value) { }

	public void set_fromDirection(MoveDirection value) { }

	public void set_fromOffset(Vector3 value) { }

	public void set_fromReferenceValue(ReferenceValue value) { }

	[CompilerGenerated]
	private void set_rectTransform(RectTransform value) { }

	public void set_startPosition(Vector3 value) { }

	public void set_toCustomValue(Vector3 value) { }

	public void set_toDirection(MoveDirection value) { }

	public void set_toOffset(Vector3 value) { }

	public void set_toReferenceValue(ReferenceValue value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public UIMoveReaction SetTarget(RectTransform target) { }

	public void UpdateValues() { }

}

