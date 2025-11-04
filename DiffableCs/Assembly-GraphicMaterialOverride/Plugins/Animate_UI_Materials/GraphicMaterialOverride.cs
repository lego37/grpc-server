namespace Plugins.Animate_UI_Materials;

[AddComponentMenu("UI/Animate UI Material/GraphicMaterialOverride")]
[ExecuteAlways]
public class GraphicMaterialOverride : BufferedMaterialModifier
{
	[CompilerGenerated]
	private sealed class <GetModifiers>d__2 : IEnumerable<IMaterialPropertyModifier>, IEnumerable, IEnumerator<IMaterialPropertyModifier>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IMaterialPropertyModifier <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public GraphicMaterialOverride <>4__this; //Field offset: 0x28
		private bool includeInactive; //Field offset: 0x30
		public bool <>3__includeInactive; //Field offset: 0x31
		private IEnumerator <>7__wrap1; //Field offset: 0x38
		private Enumerator<IMaterialPropertyModifier> <>7__wrap2; //Field offset: 0x40

		private override IMaterialPropertyModifier System.Collections.Generic.IEnumerator<Plugins.Animate_UI_Materials.IMaterialPropertyModifier>.Current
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
		public <GetModifiers>d__2(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IMaterialPropertyModifier> System.Collections.Generic.IEnumerable<Plugins.Animate_UI_Materials.IMaterialPropertyModifier>.GetEnumerator() { }

		[DebuggerHidden]
		private override IMaterialPropertyModifier System.Collections.Generic.IEnumerator<Plugins.Animate_UI_Materials.IMaterialPropertyModifier>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private List<IMaterialPropertyModifier> _modifiers; //Field offset: 0x28

	public GraphicMaterialOverride() { }

	[IteratorStateMachine(typeof(<GetModifiers>d__2))]
	public IEnumerable<IMaterialPropertyModifier> GetModifiers(bool includeInactive = false) { }

	protected virtual void ModifyMaterial(Material modifiedMaterial) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMaterialDirty() { }

}

