namespace Doozy.Runtime.Mody;

public abstract class ModyModule : MonoBehaviour, IHaveActions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ModyAction, String> <>9__9_0; //Field offset: 0x8
		public static Func<ModyAction, Boolean> <>9__20_0; //Field offset: 0x10
		public static Func<ModyAction, Boolean> <>9__20_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal string <get_actionNames>b__9_0(ModyAction a) { }

		internal bool <UpdateState>b__20_0(ModyAction action) { }

		internal bool <UpdateState>b__20_1(ModyAction action) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public string actionName; //Field offset: 0x10
		public Func<ModyAction, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal bool <StartAction>b__0(ModyAction action) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public string actionName; //Field offset: 0x10
		public Func<ModyAction, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal bool <StopAction>b__0(ModyAction action) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public string actionName; //Field offset: 0x10
		public Func<ModyAction, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal bool <FinishAction>b__0(ModyAction action) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public string actionName; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		internal bool <GetAction>b__0(ModyAction action) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public string actionName; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal bool <ContainsAction>b__0(ModyAction action) { }

	}

	[ClearOnReload(True)]
	private static readonly ListDatabase<GameObject, ModyModule> Database; //Field offset: 0x0
	[SerializeField]
	private string ModuleName; //Field offset: 0x20
	private HashSet<ModyAction> m_ModuleActions; //Field offset: 0x28
	[SerializeField]
	private ModuleState ModuleCurrentState; //Field offset: 0x30
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x34

	public IEnumerable<String> actionNames
	{
		 get { } //Length: 370
	}

	public private HashSet<ModyAction> actions
	{
		 get { } //Length: 191
		private set { } //Length: 82
	}

	public bool initialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public internal string moduleName
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public internal ModuleState state
	{
		 get { } //Length: 4
		internal set { } //Length: 4
	}

	private static ModyModule() { }

	protected ModyModule(string moduleName) { }

	public override void ActivateActions() { }

	protected override void Awake() { }

	public override bool ContainsAction(string actionName) { }

	public override void DeactivateActions() { }

	public override void Execute(string actionName, RunAction method, bool ignoreCooldown = false, bool forced = false) { }

	public override void FinishAction(string actionName) { }

	public override void FinishAllActions() { }

	public IEnumerable<String> get_actionNames() { }

	public HashSet<ModyAction> get_actions() { }

	[CompilerGenerated]
	public bool get_initialized() { }

	public string get_moduleName() { }

	public ModuleState get_state() { }

	public override ModyAction GetAction(string actionName) { }

	public static List<ModyModule> GetModules(GameObject target) { }

	public override void Initialize() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	private void RegisterToDatabase() { }

	protected private void set_actions(HashSet<ModyAction> value) { }

	[CompilerGenerated]
	protected void set_initialized(bool value) { }

	internal void set_moduleName(string value) { }

	internal void set_state(ModuleState value) { }

	protected abstract void SetupActions() { }

	protected override void Start() { }

	public override void StartAction(string actionName, bool ignoreCooldown, bool forced = false) { }

	public override void StopAction(string actionName) { }

	public override void StopAllActions() { }

	private void UnregisterFromDatabase() { }

	public void UpdateState() { }

	public override void Validate() { }

}

