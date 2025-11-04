namespace Febucci.UI.Examples;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
internal class ExampleEvents : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <AnimateCrate>d__20 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ExampleEvents <>4__this; //Field offset: 0x20
		public int crateIndex; //Field offset: 0x28
		private Transform <crate>5__2; //Field offset: 0x30
		private Vector3 <initialScale>5__3; //Field offset: 0x38
		private Vector3 <targetScale>5__4; //Field offset: 0x44
		private float <t>5__5; //Field offset: 0x50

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
		public <AnimateCrate>d__20(int <>1__state) { }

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

	[SerializeField]
	private TypewriterCore typewriter; //Field offset: 0x20
	[SerializeField]
	[TextArea(1, 5)]
	private String[] dialoguesLines; //Field offset: 0x28
	[SerializeField]
	private Sprite[] faces; //Field offset: 0x30
	[SerializeField]
	private SpriteRenderer faceRenderer; //Field offset: 0x38
	[SerializeField]
	private GameObject continueText; //Field offset: 0x40
	[SerializeField]
	private Transform[] crates; //Field offset: 0x48
	private Vector3[] cratesInitialScale; //Field offset: 0x50
	private int dialogueIndex; //Field offset: 0x58
	private int dialogueLength; //Field offset: 0x5C
	private bool currentLineShown; //Field offset: 0x60

	private bool CurrentLineShown
	{
		private get { } //Length: 5
		private set { } //Length: 108
	}

	public ExampleEvents() { }

	[CompilerGenerated]
	private void <Awake>b__17_0() { }

	[IteratorStateMachine(typeof(<AnimateCrate>d__20))]
	private IEnumerator AnimateCrate(int crateIndex) { }

	private void Awake() { }

	private void ContinueSequence() { }

	private bool get_CurrentLineShown() { }

	private void OnDestroy() { }

	private void OnMessage(EventMarker eventData) { }

	private void set_CurrentLineShown(bool value) { }

	private void Start() { }

	private bool TryGetInt(string parameter, out int result) { }

	private void Update() { }

}

