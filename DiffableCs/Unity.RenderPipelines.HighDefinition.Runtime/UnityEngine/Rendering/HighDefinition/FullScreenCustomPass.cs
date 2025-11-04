namespace UnityEngine.Rendering.HighDefinition;

public class FullScreenCustomPass : CustomPass
{
	[CompilerGenerated]
	private sealed class <RegisterMaterialForInspector>d__7 : IEnumerable<Material>, IEnumerable, IEnumerator<Material>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Material <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public FullScreenCustomPass <>4__this; //Field offset: 0x28

		private override Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.Current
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
		public <RegisterMaterialForInspector>d__7(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Material> System.Collections.Generic.IEnumerable<UnityEngine.Material>.GetEnumerator() { }

		[DebuggerHidden]
		private override Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public Material fullscreenPassMaterial; //Field offset: 0x90
	[SerializeField]
	private int materialPassIndex; //Field offset: 0x98
	public string materialPassName; //Field offset: 0xA0
	public bool fetchColorBuffer; //Field offset: 0xA8
	private int fadeValueId; //Field offset: 0xAC

	public FullScreenCustomPass() { }

	protected virtual void Execute(CustomPassContext ctx) { }

	[IteratorStateMachine(typeof(<RegisterMaterialForInspector>d__7))]
	public virtual IEnumerable<Material> RegisterMaterialForInspector() { }

	protected virtual void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

}

