namespace UnityEngine.VFX.Utility;

[DefaultExecutionOrder(1)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(VisualEffect))]
public class VFXPropertyBinder : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <GetPropertyBinders>d__17 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public VFXPropertyBinder <>4__this; //Field offset: 0x0
		private Enumerator<VFXBinderBase> <>7__wrap1; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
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
		public <GetPropertyBinders>d__17`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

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
	protected bool m_ExecuteInEditor; //Field offset: 0x20
	public List<VFXBinderBase> m_Bindings; //Field offset: 0x28
	[SerializeField]
	protected VisualEffect m_VisualEffect; //Field offset: 0x30

	public VFXPropertyBinder() { }

	[Obsolete("Use AddPropertyBinder<T>() instead")]
	public T AddParameterBinder() { }

	public T AddPropertyBinder() { }

	[Obsolete("Please use ClearPropertyBinders() instead")]
	public void ClearParameterBinders() { }

	public void ClearPropertyBinders() { }

	[Obsolete("Please use GetPropertyBinders<T>() instead")]
	public IEnumerable<T> GetParameterBinders() { }

	[IteratorStateMachine(typeof(<GetPropertyBinders>d__17`1))]
	public IEnumerable<T> GetPropertyBinders() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	private void OnValidate() { }

	private void Reload() { }

	[Obsolete("Please use RemovePropertyBinder() instead")]
	public void RemoveParameterBinder(VFXBinderBase binder) { }

	[Obsolete("Please use RemovePropertyBinders<T>() instead")]
	public void RemoveParameterBinders() { }

	public void RemovePropertyBinder(VFXBinderBase binder) { }

	public void RemovePropertyBinders() { }

	private void Reset() { }

	private static void SafeDestroy(object toDelete) { }

}

