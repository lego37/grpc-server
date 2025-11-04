namespace Doozy.Runtime.UIManager.Animators;

public abstract class BaseUIToggleAnimator : BaseTargetComponentAnimator<UIToggle>
{
	[CompilerGenerated]
	private sealed class <InitializeAfterAnimatorInitialized>d__35 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseUIToggleAnimator <>4__this; //Field offset: 0x20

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
		public <InitializeAfterAnimatorInitialized>d__35(int <>1__state) { }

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
	private Coroutine <initializeCoroutine>k__BackingField; //Field offset: 0x48

	protected abstract UnityAction addResetToOffStateCallback
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction addResetToOnStateCallback
	{
		 get { } //Length: 0
	}

	private Coroutine initializeCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected abstract UnityAction instantPlayOffAnimation
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction instantPlayOnAnimation
	{
		 get { } //Length: 0
	}

	protected abstract bool offAnimationIsActive
	{
		 get { } //Length: 0
	}

	protected abstract bool onAnimationIsActive
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction playOffAnimation
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction playOnAnimation
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction removeResetToOffStateCallback
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction removeResetToOnStateCallback
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction reverseOffAnimation
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction reverseOnAnimation
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction stopOffAnimation
	{
		 get { } //Length: 0
	}

	protected abstract UnityAction stopOnAnimation
	{
		 get { } //Length: 0
	}

	protected BaseUIToggleAnimator() { }

	[CompilerGenerated]
	private bool <InitializeAfterAnimatorInitialized>b__35_0() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	protected abstract UnityAction get_addResetToOffStateCallback() { }

	protected abstract UnityAction get_addResetToOnStateCallback() { }

	[CompilerGenerated]
	private Coroutine get_initializeCoroutine() { }

	protected abstract UnityAction get_instantPlayOffAnimation() { }

	protected abstract UnityAction get_instantPlayOnAnimation() { }

	protected abstract bool get_offAnimationIsActive() { }

	protected abstract bool get_onAnimationIsActive() { }

	protected abstract UnityAction get_playOffAnimation() { }

	protected abstract UnityAction get_playOnAnimation() { }

	protected abstract UnityAction get_removeResetToOffStateCallback() { }

	protected abstract UnityAction get_removeResetToOnStateCallback() { }

	protected abstract UnityAction get_reverseOffAnimation() { }

	protected abstract UnityAction get_reverseOnAnimation() { }

	protected abstract UnityAction get_stopOffAnimation() { }

	protected abstract UnityAction get_stopOnAnimation() { }

	[IteratorStateMachine(typeof(<InitializeAfterAnimatorInitialized>d__35))]
	private IEnumerator InitializeAfterAnimatorInitialized() { }

	public override void InstantPlayOffAnimation() { }

	public override void InstantPlayOnAnimation() { }

	protected override void OnValueChanged(ToggleValueChangedEvent evt) { }

	public override void PlayOffAnimation() { }

	public override void PlayOnAnimation() { }

	public override void ResetToOffState() { }

	public override void ResetToOnState() { }

	public override void ReverseOffAnimation() { }

	public override void ReverseOnAnimation() { }

	[CompilerGenerated]
	private void set_initializeCoroutine(Coroutine value) { }

	public override void StopOffAnimation() { }

	public override void StopOnAnimation() { }

}

