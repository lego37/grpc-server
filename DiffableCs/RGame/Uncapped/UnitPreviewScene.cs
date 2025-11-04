namespace Uncapped;

public class UnitPreviewScene : LifecycleManagedScene, IInjectMenuDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public IntKey<TransformLabel> lookAtLabel; //Field offset: 0x10

		public <>c__DisplayClass33_0() { }

		internal bool <CalculateViewParams>b__0(TransformLabelComponent x) { }

	}

	[CompilerGenerated]
	private sealed class <AutoRotate>d__35 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UnitPreviewScene <>4__this; //Field offset: 0x18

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
		public <AutoRotate>d__35(int <>1__state) { }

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
	private Transform _unitRoot; //Field offset: 0x40
	[SerializeField]
	private Transform _cameraRotator; //Field offset: 0x48
	[SerializeField]
	private float _idleAutoRotateWaitTime; //Field offset: 0x50
	[SerializeField]
	private float _autoRotateDegreesPerSecond; //Field offset: 0x54
	[SerializeField]
	private Render3DUnitConfig _unitRenderConfig; //Field offset: 0x58
	[SerializeField]
	private Camera _camera; //Field offset: 0x60
	[SerializeField]
	private AudioListenerController _listenerController; //Field offset: 0x68
	[SerializeField]
	private IntKey<TransformLabel> _lookAtLabel; //Field offset: 0x70
	[SerializeField]
	private float _3dUIFOVOffset; //Field offset: 0x74
	private Unit3DRenderer _unit3DRenderer; //Field offset: 0x78
	private UnitPreviewParameters _unitPreviewParameters; //Field offset: 0x80
	private IMenuDependenciesProvider _menuDeps; //Field offset: 0xA0
	private AudioListenerControllable _listenerControllable; //Field offset: 0xA8
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0xB0
	private UnitPoolManager _unitPool; //Field offset: 0xB8
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xC0
	private Quaternion _defaultRotatorRotation; //Field offset: 0xC8
	private float _idleStartTime; //Field offset: 0xD8
	private CoroutineHandle _autoRotateHandle; //Field offset: 0xDC

	public bool IsValid
	{
		 get { } //Length: 202
	}

	public uint RenderingMask
	{
		 get { } //Length: 26
	}

	public Camera TextureRenderCamera
	{
		 get { } //Length: 5
	}

	public Transform UnitRoot
	{
		 get { } //Length: 5
	}

	public UnitPreviewScene() { }

	[CompilerGenerated]
	private bool <RenderUnit>b__32_0(TransformLabelComponent x) { }

	[IteratorStateMachine(typeof(<AutoRotate>d__35))]
	private IEnumerator<Single> AutoRotate() { }

	public void CalculateViewParams(GameObject viewGameObject, IntKey<TransformLabel> lookAtLabel, out float fov, out Vector3 lookAt) { }

	public bool get_IsValid() { }

	public uint get_RenderingMask() { }

	public Camera get_TextureRenderCamera() { }

	public Transform get_UnitRoot() { }

	private bool HasInvalidUnitRenderConfig() { }

	public void RenderUnit(UnitPreviewParameters previewParams, bool forceUpdate = false) { }

	public void RotateUnit(float rotateDegrees) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

