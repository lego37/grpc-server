namespace UnityEngine.UI.Extensions;

[DisallowMultipleComponent]
public class ReorderableListContent : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <RefreshChildren>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReorderableListContent <>4__this; //Field offset: 0x20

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
		public <RefreshChildren>d__9(int <>1__state) { }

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

	private List<Transform> _cachedChildren; //Field offset: 0x20
	private List<ReorderableListElement> _cachedListElement; //Field offset: 0x28
	private ReorderableListElement _ele; //Field offset: 0x30
	private ReorderableList _extList; //Field offset: 0x38
	private RectTransform _rect; //Field offset: 0x40
	private bool _started; //Field offset: 0x48

	public ReorderableListContent() { }

	public void Init(ReorderableList extList) { }

	private void OnEnable() { }

	public void OnTransformChildrenChanged() { }

	[IteratorStateMachine(typeof(<RefreshChildren>d__9))]
	private IEnumerator RefreshChildren() { }

}

