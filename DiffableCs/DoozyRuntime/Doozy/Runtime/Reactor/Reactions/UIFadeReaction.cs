namespace Doozy.Runtime.Reactor.Reactions;

public class UIFadeReaction : FloatReaction
{
	[CompilerGenerated]
	private RectTransform <rectTransform>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private CanvasGroup <canvasGroup>k__BackingField; //Field offset: 0x138
	[SerializeField]
	private bool Enabled; //Field offset: 0x140
	[SerializeField]
	private float StartAlpha; //Field offset: 0x144
	[SerializeField]
	private ReferenceValue FromReferenceValue; //Field offset: 0x148
	[SerializeField]
	private ReferenceValue ToReferenceValue; //Field offset: 0x14C
	[SerializeField]
	private float FromCustomValue; //Field offset: 0x150
	[SerializeField]
	private float ToCustomValue; //Field offset: 0x154
	[SerializeField]
	private float FromOffset; //Field offset: 0x158
	[SerializeField]
	private float ToOffset; //Field offset: 0x15C

	public private CanvasGroup canvasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public float currentAlpha
	{
		 get { } //Length: 93
		 set { } //Length: 314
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

	public private RectTransform rectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public float startAlpha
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

	public UIFadeReaction() { }

	[CompilerGenerated]
	private float <SetTarget>b__44_0() { }

	[CompilerGenerated]
	private void <SetTarget>b__44_1(float value) { }

	[CompilerGenerated]
	public CanvasGroup get_canvasGroup() { }

	public float get_currentAlpha() { }

	public bool get_enabled() { }

	public float get_fromCustomValue() { }

	public float get_fromOffset() { }

	public ReferenceValue get_fromReferenceValue() { }

	[CompilerGenerated]
	public RectTransform get_rectTransform() { }

	public float get_startAlpha() { }

	public float get_toCustomValue() { }

	public float get_toOffset() { }

	public ReferenceValue get_toReferenceValue() { }

	private float GetValue(ReferenceValue referenceValue, float offset, float customValue) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void Reset() { }

	[CompilerGenerated]
	private void set_canvasGroup(CanvasGroup value) { }

	public void set_currentAlpha(float value) { }

	public void set_enabled(bool value) { }

	public void set_fromCustomValue(float value) { }

	public void set_fromOffset(float value) { }

	public void set_fromReferenceValue(ReferenceValue value) { }

	[CompilerGenerated]
	private void set_rectTransform(RectTransform value) { }

	public void set_startAlpha(float value) { }

	public void set_toCustomValue(float value) { }

	public void set_toOffset(float value) { }

	public void set_toReferenceValue(ReferenceValue value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public UIFadeReaction SetTarget(RectTransform targetRectTransform, CanvasGroup targetCanvasGroup) { }

	public void UpdateValues() { }

}

