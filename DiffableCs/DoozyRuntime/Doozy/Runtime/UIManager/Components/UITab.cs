namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UITab")]
[RequireComponent(typeof(RectTransform))]
[SelectionBase]
public class UITab : UIToggle
{
	[CompilerGenerated]
	private sealed class <UpdateConnection>d__14 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public UITab <>4__this; //Field offset: 0x28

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
		public <UpdateConnection>d__14(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private UIContainer TargetContainer; //Field offset: 0x1E8
	[CompilerGenerated]
	private bool <isConnectedToContainer>k__BackingField; //Field offset: 0x1F0

	private bool isConnectedToContainer
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public UIContainer targetContainer
	{
		 get { } //Length: 8
		 set { } //Length: 392
	}

	public UITab() { }

	protected virtual void Awake() { }

	private void ConnectToContainer(bool updateIsOn) { }

	private void DisconnectFromContainer() { }

	[CompilerGenerated]
	private bool get_isConnectedToContainer() { }

	public UIContainer get_targetContainer() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	private void set_isConnectedToContainer(bool value) { }

	public void set_targetContainer(UIContainer value) { }

	[IteratorStateMachine(typeof(<UpdateConnection>d__14))]
	private IEnumerable UpdateConnection() { }

	private void UpdateIsOnFromContainer() { }

	internal virtual void ValueChanged(bool previousValue, bool newValue, bool animateChange, bool triggerValueChanged) { }

}

