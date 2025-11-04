namespace IE.RichFX;

public class RichFXExampleSceneController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ActivateCombinationVolumeRoutine>d__21 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RichFXExampleSceneController <>4__this; //Field offset: 0x20
		public int index; //Field offset: 0x28
		private float <i>5__2; //Field offset: 0x2C
		private float <duration>5__3; //Field offset: 0x30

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
		public <ActivateCombinationVolumeRoutine>d__21(int <>1__state) { }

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
	private sealed class <AutoIncrementEffects>d__22 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RichFXExampleSceneController <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28
		private int <target>5__3; //Field offset: 0x2C
		private float <duration>5__4; //Field offset: 0x30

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
		public <AutoIncrementEffects>d__22(int <>1__state) { }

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
	private Dropdown effectCategoryDropdown; //Field offset: 0x20
	[SerializeField]
	private Volume[] postProcessVolumes; //Field offset: 0x28
	[SerializeField]
	private Volume[] combinationVolumes; //Field offset: 0x30
	[SerializeField]
	private Text effectNameText; //Field offset: 0x38
	[SerializeField]
	private bool incrementCategory; //Field offset: 0x40
	private bool releaseMode; //Field offset: 0x41
	private List<Int32> volumeSelectedIndices; //Field offset: 0x48
	private int currentSelectedVolume; //Field offset: 0x50
	private bool categoryVolumesActive; //Field offset: 0x54
	private int activeCombinationVolume; //Field offset: 0x58
	private Coroutine activateCombVolume; //Field offset: 0x60

	public RichFXExampleSceneController() { }

	private void ActivateCombinationVolume(int index, string combVolumeName) { }

	[IteratorStateMachine(typeof(<ActivateCombinationVolumeRoutine>d__21))]
	private IEnumerator ActivateCombinationVolumeRoutine(int index) { }

	[IteratorStateMachine(typeof(<AutoIncrementEffects>d__22))]
	private IEnumerator AutoIncrementEffects() { }

	private void Awake() { }

	private void CurrentCategoryVolumeActivation(bool enabled) { }

	private void DeactivateCombinationVolumes() { }

	public void DropdownValueChanged() { }

	public void NextButton() { }

	public void PreviousButton() { }

	private void Start() { }

	private void Update() { }

	private void UpdateUI(string overrideName = "") { }

}

