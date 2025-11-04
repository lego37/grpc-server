namespace Doozy.Runtime.Common.Layouts;

[AddComponentMenu("UI/Layouts/UIBehaviour Handler")]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class UIBehaviourHandler : UIBehaviour
{
	[CompilerGenerated]
	private sealed class <DelayedSetDirty>d__39 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIBehaviourHandler <>4__this; //Field offset: 0x20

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
		public <DelayedSetDirty>d__39(int <>1__state) { }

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

	public bool ForceRebuild; //Field offset: 0x20
	private RectTransform m_RectTransform; //Field offset: 0x28
	private LayoutGroup m_LayoutGroup; //Field offset: 0x30
	[CompilerGenerated]
	private UnityAction <onRectTransformDimensionsChanged>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <lastDirty>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Coroutine <setDirtyCoroutine>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private int <lastRefreshLayout>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private int <activeChildCount>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <hasLayoutGroup>k__BackingField; //Field offset: 0x58

	private int activeChildCount
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private bool hasLayoutGroup
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private int lastDirty
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private int lastRefreshLayout
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public LayoutGroup layoutGroup
	{
		 get { } //Length: 340
	}

	public UnityAction onRectTransformDimensionsChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 340
	}

	private Coroutine setDirtyCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public UIBehaviourHandler() { }

	protected virtual void Awake() { }

	[IteratorStateMachine(typeof(<DelayedSetDirty>d__39))]
	private IEnumerator DelayedSetDirty() { }

	public void ForceRebuildLayoutImmediate() { }

	[CompilerGenerated]
	private int get_activeChildCount() { }

	[CompilerGenerated]
	private bool get_hasLayoutGroup() { }

	[CompilerGenerated]
	private int get_lastDirty() { }

	[CompilerGenerated]
	private int get_lastRefreshLayout() { }

	public LayoutGroup get_layoutGroup() { }

	[CompilerGenerated]
	public UnityAction get_onRectTransformDimensionsChanged() { }

	public RectTransform get_rectTransform() { }

	[CompilerGenerated]
	private Coroutine get_setDirtyCoroutine() { }

	private void LateUpdate() { }

	public void MarkLayoutForRebuild() { }

	protected virtual void OnEnable() { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public void RefreshLayout() { }

	[CompilerGenerated]
	private void set_activeChildCount(int value) { }

	[CompilerGenerated]
	private void set_hasLayoutGroup(bool value) { }

	[CompilerGenerated]
	private void set_lastDirty(int value) { }

	[CompilerGenerated]
	private void set_lastRefreshLayout(int value) { }

	[CompilerGenerated]
	public void set_onRectTransformDimensionsChanged(UnityAction value) { }

	[CompilerGenerated]
	private void set_setDirtyCoroutine(Coroutine value) { }

	public void SetDirty() { }

}

