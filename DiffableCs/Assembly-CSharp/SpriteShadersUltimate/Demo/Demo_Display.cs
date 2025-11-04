namespace SpriteShadersUltimate.Demo;

public class Demo_Display : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <CycleShader>d__19 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Demo_Display <>4__this; //Field offset: 0x20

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
		public <CycleShader>d__19(int <>1__state) { }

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
	private sealed class <HandlePosition>d__20 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Demo_Display <>4__this; //Field offset: 0x20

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
		public <HandlePosition>d__20(int <>1__state) { }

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

	public static Demo_Display selected; //Field offset: 0x0
	[Header("Material Settings:")]
	public string firstProperty; //Field offset: 0x20
	public bool ignorePlayer; //Field offset: 0x28
	public float cycleTime; //Field offset: 0x2C
	private Transform shader; //Field offset: 0x30
	private Material frameMaterial; //Field offset: 0x38
	private bool isHovered; //Field offset: 0x40
	private float lastScale; //Field offset: 0x44
	private float activeUntil; //Field offset: 0x48
	private int mainIndex; //Field offset: 0x4C
	private Renderer mainRenderer; //Field offset: 0x50
	private Material mainMaterial; //Field offset: 0x58
	private Transform extraSprites; //Field offset: 0x60
	private int row; //Field offset: 0x68
	private int slot; //Field offset: 0x6C
	private int maxSlots; //Field offset: 0x70
	private float camWidth; //Field offset: 0x74

	public Demo_Display() { }

	public void ChangeIndex() { }

	[IteratorStateMachine(typeof(<CycleShader>d__19))]
	private IEnumerator CycleShader() { }

	public void Deselect() { }

	private Transform GetMainSprite(int index) { }

	[IteratorStateMachine(typeof(<HandlePosition>d__20))]
	private IEnumerator HandlePosition() { }

	public bool HasAlternatives() { }

	public Material InstantiateMaterial() { }

	private void OnMouseDown() { }

	private void OnMouseExit() { }

	private void OnMouseOver() { }

	public void ResetMaterial() { }

	public void Select() { }

	private void Start() { }

	private void Update() { }

	public void UpdateIndex() { }

	private void UpdatePosition() { }

}

