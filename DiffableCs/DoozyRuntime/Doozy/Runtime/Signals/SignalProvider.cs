namespace Doozy.Runtime.Signals;

public abstract class SignalProvider : MonoBehaviour, ISignalProvider
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		public ProviderId providerId; //Field offset: 0x10

		public <>c__DisplayClass52_0() { }

		internal bool <GetProviderType>b__0(ProviderAttributes a) { }

		internal bool <GetProviderType>b__1(ProviderAttributes a) { }

	}

	[CompilerGenerated]
	private sealed class <ExecuteCooldown>d__48 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SignalProvider <>4__this; //Field offset: 0x20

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
		public <ExecuteCooldown>d__48(int <>1__state) { }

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

	internal static class Global
	{
		internal static class Input
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0
				public static Func<Name, String> <>9__1_0; //Field offset: 0x8

				private static <>c() { }

				public <>c() { }

				internal string <GetProviderNames>b__1_0(Name name) { }

			}

			internal enum Name
			{
				BackButton = 0,
			}

			public const string k_ProviderCategory = "Input"; //Field offset: 0x0
			public static readonly List<ProviderAttributes> AttributesList; //Field offset: 0x0

			private static Input() { }

			public static ISignalProvider Get(Name providerName, GameObject signalSource) { }

			public static ProviderId GetProviderId(Name providerName) { }

			public static IEnumerable<String> GetProviderNames() { }

		}

		public const ProviderType k_ProviderType = 1; //Field offset: 0x0

		public static IEnumerable<ProviderAttributes> GetAttributesList(string category) { }

		public static IEnumerable<String> GetProviderCategories() { }

		public static IEnumerable<String> GetProviderNames(string category) { }

	}

	internal static class Local
	{
		internal static class Pointer
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0
				public static Func<Name, String> <>9__1_0; //Field offset: 0x8

				private static <>c() { }

				public <>c() { }

				internal string <GetProviderNames>b__1_0(Name name) { }

			}

			internal enum Name
			{
				Click = 0,
				DoubleClick = 1,
				Down = 2,
				Enter = 3,
				Exit = 4,
				LeftClick = 5,
				LongClick = 6,
				MiddleClick = 7,
				RightClick = 8,
				Up = 9,
			}

			public const string k_ProviderCategory = "Pointer"; //Field offset: 0x0
			public static readonly List<ProviderAttributes> AttributesList; //Field offset: 0x0

			private static Pointer() { }

			public static ISignalProvider Get(Name providerName, GameObject signalSource) { }

			public static ProviderId GetProviderId(Name providerName) { }

			public static IEnumerable<String> GetProviderNames() { }

		}

		internal static class UI
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0
				public static Func<Name, String> <>9__1_0; //Field offset: 0x8

				private static <>c() { }

				public <>c() { }

				internal string <GetProviderNames>b__1_0(Name name) { }

			}

			internal enum Name
			{
				Deselected = 0,
				Selected = 1,
				Submit = 2,
			}

			public const string k_ProviderCategory = "UI"; //Field offset: 0x0
			public static readonly List<ProviderAttributes> AttributesList; //Field offset: 0x0

			private static UI() { }

			public static ISignalProvider Get(Name providerName, GameObject signalSource) { }

			public static ProviderId GetProviderId(Name providerName) { }

			public static IEnumerable<String> GetProviderNames() { }

		}

		public const ProviderType k_ProviderType = 0; //Field offset: 0x0

		public static IEnumerable<ProviderAttributes> GetAttributesList(string category) { }

		public static IEnumerable<String> GetProviderCategories() { }

		public static IEnumerable<String> GetProviderNames(string category) { }

	}

	[CompilerGenerated]
	private readonly ProviderAttributes <attributes>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private SignalStream <stream>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <isConnected>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private ProviderState ProviderCurrentState; //Field offset: 0x4C
	[CompilerGenerated]
	private UnityAction<ProviderState> <onStateChanged>k__BackingField; //Field offset: 0x50
	[SerializeField]
	private float SignalCooldown; //Field offset: 0x58
	[SerializeField]
	private Timescale SignalTimescale; //Field offset: 0x5C
	private Coroutine m_CooldownCoroutine; //Field offset: 0x60

	public override ProviderAttributes attributes
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float cooldown
	{
		 get { } //Length: 17
		 set { } //Length: 35
	}

	public private ProviderState currentState
	{
		 get { } //Length: 4
		private set { } //Length: 25
	}

	public bool inCooldown
	{
		 get { } //Length: 8
	}

	public bool isActive
	{
		 get { } //Length: 18
	}

	public private override bool isConnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool isIdle
	{
		 get { } //Length: 8
	}

	public bool isRunning
	{
		 get { } //Length: 8
	}

	public internal bool isTimescaleIndependent
	{
		 get { } //Length: 8
		internal set { } //Length: 28
	}

	public UnityAction<ProviderState> onStateChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public private override SignalStream stream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected SignalProvider(ProviderType providerType, string providerCategory, string providerName, Type typeOfProvider) { }

	protected override void Awake() { }

	public override void CloseStream() { }

	[IteratorStateMachine(typeof(<ExecuteCooldown>d__48))]
	protected IEnumerator ExecuteCooldown() { }

	[CompilerGenerated]
	public override ProviderAttributes get_attributes() { }

	public float get_cooldown() { }

	public ProviderState get_currentState() { }

	public bool get_inCooldown() { }

	public bool get_isActive() { }

	[CompilerGenerated]
	public override bool get_isConnected() { }

	public bool get_isIdle() { }

	public bool get_isRunning() { }

	public bool get_isTimescaleIndependent() { }

	[CompilerGenerated]
	public UnityAction<ProviderState> get_onStateChanged() { }

	[CompilerGenerated]
	public override SignalStream get_stream() { }

	public static IEnumerable<String> GetProviderCategories(ProviderType providerType) { }

	public static IEnumerable<String> GetProviderNames(ProviderType providerType, string category) { }

	public static Type GetProviderType(ProviderId providerId) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void OpenStream() { }

	public override bool SendSignal() { }

	public bool SendSignal(string message) { }

	public override bool SendSignal(T signalValue) { }

	public bool SendSignal(T signalValue, string message) { }

	public void set_cooldown(float value) { }

	private void set_currentState(ProviderState value) { }

	[CompilerGenerated]
	private void set_isConnected(bool value) { }

	internal void set_isTimescaleIndependent(bool value) { }

	[CompilerGenerated]
	public void set_onStateChanged(UnityAction<ProviderState> value) { }

	[CompilerGenerated]
	private void set_stream(SignalStream value) { }

	public void StartCooldown() { }

	public void StopCooldown() { }

}

