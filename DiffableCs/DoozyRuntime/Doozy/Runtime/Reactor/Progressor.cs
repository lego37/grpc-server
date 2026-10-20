namespace Doozy.Runtime.Reactor;

[AddComponentMenu("Reactor/Progressor")]
public class Progressor : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ProgressTarget, Boolean> <>9__51_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ValidateTargets>b__51_0(ProgressTarget t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass71_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass71_0() { }

		internal bool <GetProgressors>b__0(Progressor p) { }

		internal bool <GetProgressors>b__1(Progressor button) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass72_0
	{
		public string name; //Field offset: 0x10

		public <>c__DisplayClass72_0() { }

		internal bool <GetAllProgressorsInCategory>b__0(Progressor p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		public string name; //Field offset: 0x10

		public <>c__DisplayClass73_0() { }

		internal bool <GetAllProgressorsByName>b__0(Progressor p) { }

	}

	[CompilerGenerated]
	private static HashSet<Progressor> <database>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private List<ProgressTarget> ProgressTargets; //Field offset: 0x20
	[SerializeField]
	private List<Progressor> ProgressorTargets; //Field offset: 0x28
	[SerializeField]
	protected float FromValue; //Field offset: 0x30
	[SerializeField]
	protected float ToValue; //Field offset: 0x34
	[SerializeField]
	protected float CurrentValue; //Field offset: 0x38
	[SerializeField]
	protected float Progress; //Field offset: 0x3C
	[SerializeField]
	protected float CustomResetValue; //Field offset: 0x40
	[SerializeField]
	protected FloatReaction Reaction; //Field offset: 0x48
	public ResetValue ResetValueOnEnable; //Field offset: 0x50
	public FloatEvent OnValueChanged; //Field offset: 0x58
	public FloatEvent OnProgressChanged; //Field offset: 0x60
	public FloatEvent OnValueIncremented; //Field offset: 0x68
	public FloatEvent OnValueDecremented; //Field offset: 0x70
	public ModyEvent OnValueReset; //Field offset: 0x78
	public ModyEvent OnValueReachedFromValue; //Field offset: 0x80
	public ModyEvent OnValueReachedToValue; //Field offset: 0x88
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x90
	public ProgressorId Id; //Field offset: 0x98

	public float currentValue
	{
		 get { } //Length: 6
	}

	public float customResetValue
	{
		 get { } //Length: 6
		 set { } //Length: 32
	}

	public private static HashSet<Progressor> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	public float fromValue
	{
		 get { } //Length: 6
		 set { } //Length: 126
	}

	public bool initialized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float progress
	{
		 get { } //Length: 6
	}

	public List<Progressor> progressorTargets
	{
		 get { } //Length: 35
	}

	public List<ProgressTarget> progressTargets
	{
		 get { } //Length: 35
	}

	public FloatReaction reaction
	{
		 get { } //Length: 35
	}

	public float toValue
	{
		 get { } //Length: 6
		 set { } //Length: 126
	}

	private static Progressor() { }

	protected Progressor() { }

	[CompilerGenerated]
	private void <UpdateProgressor>b__54_0(ProgressTarget t) { }

	[CompilerGenerated]
	private void <UpdateProgressor>b__54_1(Progressor p) { }

	protected override void Awake() { }

	protected static void CleanDatabase() { }

	public float get_currentValue() { }

	public float get_customResetValue() { }

	[CompilerGenerated]
	public static HashSet<Progressor> get_database() { }

	public float get_fromValue() { }

	[CompilerGenerated]
	public bool get_initialized() { }

	public float get_progress() { }

	public List<Progressor> get_progressorTargets() { }

	public List<ProgressTarget> get_progressTargets() { }

	public FloatReaction get_reaction() { }

	public float get_toValue() { }

	public static IEnumerable<Progressor> GetAllProgressorsByName(string name) { }

	public static IEnumerable<Progressor> GetAllProgressorsInCategory(string name) { }

	public float GetDuration() { }

	public static IEnumerable<Progressor> GetProgressors(string category, string name) { }

	public float GetStartDelay() { }

	public float GetTotalDuration() { }

	public override void Initialize() { }

	protected void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[ExecuteOnReload]
	private static void OnReload() { }

	public void Play(bool inReverse = false) { }

	public void Play(PlayDirection direction) { }

	public void PlayToProgress(float toProgress) { }

	public void PlayToValue(float value) { }

	protected void ResetCurrentValue(ResetValue resetValue) { }

	public void ResetToStartValues() { }

	public void Reverse() { }

	public void Rewind() { }

	public void set_customResetValue(float value) { }

	[CompilerGenerated]
	private static void set_database(HashSet<Progressor> value) { }

	public void set_fromValue(float value) { }

	[CompilerGenerated]
	public void set_initialized(bool value) { }

	public void set_toValue(float value) { }

	public List<Heartbeat> SetHeartbeat() { }

	public void SetProgressAt(float targetProgress) { }

	public void SetProgressAtOne() { }

	public void SetProgressAtZero() { }

	public void SetValueAt(float value) { }

	public void Stop() { }

	public override void UpdateProgressor() { }

	private void ValidateTargets() { }

}

