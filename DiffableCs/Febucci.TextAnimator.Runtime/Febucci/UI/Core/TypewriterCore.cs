namespace Febucci.UI.Core;

[DisallowMultipleComponent]
[RequireComponent(typeof(TAnimCore))]
public abstract class TypewriterCore : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <HideTextRoutine>d__40 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TypewriterCore <>4__this; //Field offset: 0x20
		private TypingInfo <typingInfo>5__2; //Field offset: 0x28
		private Int32[] <indexes>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x38
		private float <timeToWait>5__5; //Field offset: 0x3C
		private float <deltaTime>5__6; //Field offset: 0x40

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <HideTextRoutine>d__40(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ShowTextRoutine>d__28 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TypewriterCore <>4__this; //Field offset: 0x20
		private TypingInfo <typingInfo>5__2; //Field offset: 0x28
		private bool <actionsEnabled>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x34
		private float <timeToWait>5__5; //Field offset: 0x38
		private float <deltaTime>5__6; //Field offset: 0x3C
		private int <maxIndex>5__7; //Field offset: 0x40
		private int <a>5__8; //Field offset: 0x44

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <ShowTextRoutine>d__28(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal enum DisappearanceOrientation
	{
		SameAsTypewriter = 0,
		Inverted = 1,
		Random = 2,
	}

	[Flags]
	internal enum StartTypewriterMode
	{
		FromScriptOnly = 0,
		OnEnable = 1,
		OnShowText = 2,
		AutomaticallyFromAllEvents = 3,
	}

	private TAnimCore _textAnimator; //Field offset: 0x20
	[SerializeField]
	[Tooltip("True if you want to shows the text dynamically")]
	public bool useTypeWriter; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Controls from which method(s) the typewriter will automatically start/resume. Default is 'Automatic'")]
	public StartTypewriterMode startTypewriterMode; //Field offset: 0x2C
	public bool hideAppearancesOnSkip; //Field offset: 0x30
	public bool hideDisappearancesOnSkip; //Field offset: 0x31
	[SerializeField]
	[Tooltip("True = plays all remaining events once the typewriter has been skipped during a show routine")]
	private bool triggerEventsOnSkip; //Field offset: 0x32
	[SerializeField]
	[Tooltip("True = resets the typewriter speed every time a new text is set/shown")]
	public bool resetTypingSpeedAtStartup; //Field offset: 0x33
	[SerializeField]
	public DisappearanceOrientation disappearanceOrientation; //Field offset: 0x34
	public UnityEvent onTextShowed; //Field offset: 0x38
	public UnityEvent onTypewriterStart; //Field offset: 0x40
	public UnityEvent onTextDisappeared; //Field offset: 0x48
	public CharacterEvent onCharacterVisible; //Field offset: 0x50
	public MessageEvent onMessage; //Field offset: 0x58
	[CompilerGenerated]
	private bool <isShowingText>k__BackingField; //Field offset: 0x60
	private Coroutine showRoutine; //Field offset: 0x68
	private Coroutine nestedActionRoutine; //Field offset: 0x70
	[CompilerGenerated]
	private bool <isHidingText>k__BackingField; //Field offset: 0x78
	private Coroutine hideRoutine; //Field offset: 0x80
	private Coroutine nestedHideRoutine; //Field offset: 0x88
	private float internalSpeed; //Field offset: 0x90
	private int latestActionTriggered; //Field offset: 0x94
	private int latestEventTriggered; //Field offset: 0x98

	[Obsolete("Please use 'isShowingText' instead")]
	protected bool isBaseInsideRoutine
	{
		 get { } //Length: 5
	}

	public private bool isHidingText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool isShowingText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[Obsolete("Please use 'TextAnimator' instead")]
	public TAnimCore textAnimator
	{
		 get { } //Length: 7
	}

	public TAnimCore TextAnimator
	{
		 get { } //Length: 455
	}

	[Obsolete("Please set the speed through 'SetTypewriterSpeed' method instead")]
	protected float typewriterPlayerSpeed
	{
		 get { } //Length: 9
		 set { } //Length: 31
	}

	[Obsolete("Please skip the typewriter via the 'SkipTypewriter' method instead")]
	protected bool wantsToSkip
	{
		 get { } //Length: 62
		 set { } //Length: 12
	}

	protected TypewriterCore() { }

	protected bool get_isBaseInsideRoutine() { }

	[CompilerGenerated]
	public bool get_isHidingText() { }

	[CompilerGenerated]
	public bool get_isShowingText() { }

	public TAnimCore get_textAnimator() { }

	public TAnimCore get_TextAnimator() { }

	protected float get_typewriterPlayerSpeed() { }

	protected bool get_wantsToSkip() { }

	private float GetDeltaTime(TypingInfo typingInfo) { }

	protected abstract float GetWaitAppearanceTimeOf(int charIndex) { }

	protected override float GetWaitDisappearanceTimeOf(int charIndex) { }

	[IteratorStateMachine(typeof(<HideTextRoutine>d__40))]
	private IEnumerator HideTextRoutine() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[CompilerGenerated]
	private void set_isHidingText(bool value) { }

	[CompilerGenerated]
	private void set_isShowingText(bool value) { }

	protected void set_typewriterPlayerSpeed(float value) { }

	protected void set_wantsToSkip(bool value) { }

	public void SetTypewriterSpeed(float value) { }

	public void ShowText(string text) { }

	[IteratorStateMachine(typeof(<ShowTextRoutine>d__28))]
	private IEnumerator ShowTextRoutine() { }

	private static Int32[] ShuffleArray(Int32[] array) { }

	public void SkipTypewriter() { }

	[ContextMenu("Start Disappearing Text")]
	public void StartDisappearingText() { }

	public void StartShowingText(bool restart = false) { }

	[ContextMenu("Stop Disappearing Text")]
	public void StopDisappearingText() { }

	public void StopShowingText() { }

	private void TriggerEventsBeforeAction(int maxIndex, ActionMarker action) { }

	private void TriggerEventsUntil(int maxIndex) { }

	public void TriggerRemainingEvents() { }

	public void TriggerVisibleEvents() { }

}

