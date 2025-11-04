namespace Uncapped.UI.Doozy.Runtime;

[RequireComponent(typeof(UISelectableColorAnimator))]
public class UISelectableColorAnimatorBindReceiver : MonoBehaviour, IInitializeHandler
{
	[CompilerGenerated]
	private sealed class <FinishInitializationFrame>d__3 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UISelectableColorAnimatorBindReceiver <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <FinishInitializationFrame>d__3(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private UISelectableColorAnimator _animator; //Field offset: 0x20
	private bool _isInitializationFrame; //Field offset: 0x28
	private IntKey<ColorType> _normalColor; //Field offset: 0x2C
	private IntKey<ColorType> _highlightedColor; //Field offset: 0x30
	private IntKey<ColorType> _pressedColor; //Field offset: 0x34
	private IntKey<ColorType> _disabledColor; //Field offset: 0x38

	[Tooltip("For editor preview debugging only. These values will not be saved. INVALID_SELECTION will not modify the color.")]
	public IntKey<ColorType> DisabledColor
	{
		 get { } //Length: 4
		 set { } //Length: 151
	}

	[Tooltip("For editor preview debugging only. These values will not be saved. INVALID_SELECTION will not modify the color.")]
	public IntKey<ColorType> HighlightedColor
	{
		 get { } //Length: 4
		 set { } //Length: 151
	}

	[Tooltip("For editor preview debugging only. These values will not be saved. INVALID_SELECTION will not modify the color.")]
	public IntKey<ColorType> NormalColor
	{
		 get { } //Length: 4
		 set { } //Length: 167
	}

	[Tooltip("For editor preview debugging only. These values will not be saved. INVALID_SELECTION will not modify the color.")]
	public IntKey<ColorType> PressedColor
	{
		 get { } //Length: 4
		 set { } //Length: 151
	}

	public UISelectableColorAnimatorBindReceiver() { }

	[IteratorStateMachine(typeof(<FinishInitializationFrame>d__3))]
	private IEnumerator<Single> FinishInitializationFrame() { }

	public IntKey<ColorType> get_DisabledColor() { }

	public IntKey<ColorType> get_HighlightedColor() { }

	public IntKey<ColorType> get_NormalColor() { }

	public IntKey<ColorType> get_PressedColor() { }

	private void GetComponent() { }

	public void set_DisabledColor(IntKey<ColorType> value) { }

	public void set_HighlightedColor(IntKey<ColorType> value) { }

	public void set_NormalColor(IntKey<ColorType> value) { }

	public void set_PressedColor(IntKey<ColorType> value) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private void UpdateTargetColor(UISelectionState state, IntKey<ColorType> color) { }

}

