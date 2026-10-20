namespace Uncapped.UI;

public class UIUnit3DRenderer : UIObject, IInjectMenuDependencies, ICreateHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public UIUnit3DRenderer <>4__this; //Field offset: 0x10
		public UnitPreviewParameters loadParams; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal void <LoadUnitAndCosmetics>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <ShowUnitAtEndOfFrame>d__18 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIUnit3DRenderer <>4__this; //Field offset: 0x18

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
		public <ShowUnitAtEndOfFrame>d__18(int <>1__state) { }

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

	[SerializeField]
	private Transform _unitRoot; //Field offset: 0x38
	private Unit3DRenderer _unit3DRenderer; //Field offset: 0x40
	private UnitPreviewParameters _previewParams; //Field offset: 0x48
	private CoroutineHandle _showAtEndOfFrameHandle; //Field offset: 0x68
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x70
	private UnitPoolManager _unitPool; //Field offset: 0x78
	private SignalRouter _signalRouter; //Field offset: 0x80
	private Camera _uiCamera; //Field offset: 0x88
	private Render3DUnitConfig _renderConfig; //Field offset: 0x90
	private FeatureToggles _featureToggles; //Field offset: 0x98

	public UIUnit3DRenderer() { }

	private void HideUnit() { }

	public virtual void Initialize() { }

	private void LoadUnitAndCosmetics() { }

	private void On3dUIChanged(ValueChangedArgs<Boolean> _) { }

	private void OnResetSystemsAndManagersSignal(ResetSystemsAndManagersSignal _) { }

	public virtual void Release() { }

	private void ShowUnit() { }

	[IteratorStateMachine(typeof(<ShowUnitAtEndOfFrame>d__18))]
	private IEnumerator<Single> ShowUnitAtEndOfFrame() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	public void UpdateUnit(UnitPreviewParameters previewParams) { }

}

