namespace Doozy.Runtime.UIManager.Input;

[AddComponentMenu("Input/Back Button")]
[DisallowMultipleComponent]
public class BackButton : SingletonBehaviour<BackButton>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static UnityAction<Signal> <>9__58_0; //Field offset: 0x8
		public static UnityAction<Signal> <>9__58_1; //Field offset: 0x10
		public static Func<InputToSignal, Boolean> <>9__68_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <AddInputToSignalToGameObject>b__68_0(InputToSignal i) { }

		internal void <Start>b__58_0(Signal signal) { }

		internal void <Start>b__58_1(Signal signal) { }

	}

	[CompilerGenerated]
	private sealed class <Start>d__58 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BackButton <>4__this; //Field offset: 0x20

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
		public <Start>d__58(int <>1__state) { }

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

	public const string k_BackButtonVirtualButtonName = "Cancel"; //Field offset: 0x0
	public const string k_StreamCategory = "Input"; //Field offset: 0x0
	public const string k_StreamName = "BackButton"; //Field offset: 0x0
	public const string k_StreamNameIgnoreDisabled = "BackButton.IgnoreDisabledState"; //Field offset: 0x0
	public const string k_StreamNameOnEnabled = "BackButton.Enabled"; //Field offset: 0x0
	public const string k_StreamNameOnDisabled = "BackButton.Disabled"; //Field offset: 0x0
	public const string k_ButtonName = "Back"; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_streamIgnoreDisabled; //Field offset: 0x8
	[ClearOnReload]
	private static SignalStream s_streamOnEnabled; //Field offset: 0x10
	[ClearOnReload]
	private static SignalStream s_streamOnDisabled; //Field offset: 0x18
	[CompilerGenerated]
	private static SignalReceiver <inputStreamReceiver>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static SignalReceiver <buttonStreamReceiver>k__BackingField; //Field offset: 0x28
	private int m_BackButtonDisableLevel; //Field offset: 0x20
	private double m_LastTimeBackButtonWasExecuted; //Field offset: 0x28
	[CompilerGenerated]
	private bool <hasInput>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x31

	[ClearOnReload]
	private static SignalReceiver buttonStreamReceiver
	{
		[CompilerGenerated]
		private get { } //Length: 60
		[CompilerGenerated]
		private set { } //Length: 151
	}

	public bool canFire
	{
		 get { } //Length: 47
	}

	public static float cooldown
	{
		 get { } //Length: 69
	}

	public private bool hasInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool inCooldown
	{
		 get { } //Length: 185
	}

	private bool initialized
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	[ClearOnReload]
	private static SignalReceiver inputStreamReceiver
	{
		[CompilerGenerated]
		private get { } //Length: 60
		[CompilerGenerated]
		private set { } //Length: 151
	}

	public bool isDisabled
	{
		 get { } //Length: 21
	}

	public bool isEnabled
	{
		 get { } //Length: 21
	}

	public static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	public static SignalStream stream
	{
		 get { } //Length: 265
	}

	public static SignalStream streamIgnoreDisabled
	{
		 get { } //Length: 266
	}

	public static SignalStream streamOnDisabled
	{
		 get { } //Length: 266
	}

	public static SignalStream streamOnEnabled
	{
		 get { } //Length: 266
	}

	public BackButton() { }

	private static void AddInputToSignalToGameObject(GameObject target) { }

	protected virtual void Awake() { }

	public void CheckForInput() { }

	private static void ConnectToButtonStream() { }

	private static void ConnectToInputStream() { }

	public static void Disable() { }

	private static void DisconnectFromButtonStream() { }

	private static void DisconnectFromInputStream() { }

	public static void Enable() { }

	public static void EnableByForce() { }

	public static void Fire() { }

	public static void Fire(InputSignalData data) { }

	[CompilerGenerated]
	private static SignalReceiver get_buttonStreamReceiver() { }

	public bool get_canFire() { }

	public static float get_cooldown() { }

	[CompilerGenerated]
	public bool get_hasInput() { }

	public bool get_inCooldown() { }

	[CompilerGenerated]
	private bool get_initialized() { }

	public static UIManagerInputSettings get_inputSettings() { }

	[CompilerGenerated]
	private static SignalReceiver get_inputStreamReceiver() { }

	public bool get_isDisabled() { }

	public bool get_isEnabled() { }

	public static bool get_multiplayerMode() { }

	public static SignalStream get_stream() { }

	public static SignalStream get_streamIgnoreDisabled() { }

	public static SignalStream get_streamOnDisabled() { }

	public static SignalStream get_streamOnEnabled() { }

	public static void Initialize() { }

	public static bool IsDisabled() { }

	public static bool IsEnabled() { }

	protected virtual void OnDestroy() { }

	private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode) { }

	[CompilerGenerated]
	private static void set_buttonStreamReceiver(SignalReceiver value) { }

	[CompilerGenerated]
	private void set_hasInput(bool value) { }

	[CompilerGenerated]
	private void set_initialized(bool value) { }

	[CompilerGenerated]
	private static void set_inputStreamReceiver(SignalReceiver value) { }

	[IteratorStateMachine(typeof(<Start>d__58))]
	private IEnumerator Start() { }

}

