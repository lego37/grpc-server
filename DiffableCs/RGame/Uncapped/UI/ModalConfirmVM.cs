namespace Uncapped.UI;

public class ModalConfirmVM : UINavigationStackVM<ModalConfirmModel>, ISerializableModelReceiver
{
	[CompilerGenerated]
	private sealed class <StartCountdown>d__35 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public int countdownValue; //Field offset: 0x18
		public ModalConfirmVM <>4__this; //Field offset: 0x20
		private int <currentTime>5__2; //Field offset: 0x28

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
		public <StartCountdown>d__35(int <>1__state) { }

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

	internal enum CloseAction
	{
		None = 0,
		Confirm = 1,
		Cancel = 2,
	}

	private LocalizedString _title; //Field offset: 0x70
	private LocalizedString _body; //Field offset: 0x78
	private string _bodyArg; //Field offset: 0x80
	private LocalizedString _confirmButtonText; //Field offset: 0x88
	private LocalizedString _cancelButtonText; //Field offset: 0x90
	public bool CloseOnConfirm; //Field offset: 0x98
	public Action ConfirmPerformed; //Field offset: 0xA0
	public Action CancelPerformed; //Field offset: 0xA8
	private CoroutineHandle _countdownHandle; //Field offset: 0xB0
	private CloseAction _closeAction; //Field offset: 0xB4

	public private LocalizedString Body
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public string BodyArg
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public private LocalizedString CancelButtonText
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private LocalizedString ConfirmButtonText
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private LocalizedString Title
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public ModalConfirmVM() { }

	public virtual void Back() { }

	public LocalizedString get_Body() { }

	public string get_BodyArg() { }

	public LocalizedString get_CancelButtonText() { }

	public LocalizedString get_ConfirmButtonText() { }

	public LocalizedString get_Title() { }

	public virtual void Initialize() { }

	public void OnCancel() { }

	private void OnCancelInternal() { }

	public void OnConfirm() { }

	private void OnConfirmInternal() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_Body(LocalizedString value) { }

	public void set_BodyArg(string value) { }

	private void set_CancelButtonText(LocalizedString value) { }

	private void set_ConfirmButtonText(LocalizedString value) { }

	private void set_Title(LocalizedString value) { }

	[IteratorStateMachine(typeof(<StartCountdown>d__35))]
	private IEnumerator<Single> StartCountdown(int countdownValue) { }

	private override void Uncapped.UI.ISerializableModelReceiver.UpdateModel(ISerializableModel model) { }

}

