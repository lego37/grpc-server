namespace Doozy.Runtime.UIManager.Content;

public class UIStopwatch : DateTimeComponent
{
	internal struct Lap
	{
		[CompilerGenerated]
		private int <lapNumber>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private TimeSpan <lapTime>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private TimeSpan <lapDuration>k__BackingField; //Field offset: 0x10

		public private TimeSpan lapDuration
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private int lapNumber
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 3
			[CompilerGenerated]
			private set { } //Length: 3
		}

		public private TimeSpan lapTime
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public Lap(int lapNumber, TimeSpan lapTime, TimeSpan lapDuration) { }

		[CompilerGenerated]
		[IsReadOnly]
		public TimeSpan get_lapDuration() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_lapNumber() { }

		[CompilerGenerated]
		[IsReadOnly]
		public TimeSpan get_lapTime() { }

		[CompilerGenerated]
		private void set_lapDuration(TimeSpan value) { }

		[CompilerGenerated]
		private void set_lapNumber(int value) { }

		[CompilerGenerated]
		private void set_lapTime(TimeSpan value) { }

	}

	[CompilerGenerated]
	private int <currentLapIndex>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private List<Lap> <laps>k__BackingField; //Field offset: 0x108
	public ModyEvent OnLap; //Field offset: 0x110
	[CompilerGenerated]
	private TimeSpan <previousLapTime>k__BackingField; //Field offset: 0x118

	public int currentLapIndex
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int currentLapNumber
	{
		 get { } //Length: 9
	}

	public List<Lap> laps
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnityEvent onLapEvent
	{
		 get { } //Length: 30
	}

	private TimeSpan previousLapTime
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public UIStopwatch() { }

	public void AddLap() { }

	protected virtual void Awake() { }

	public virtual void CancelTimer() { }

	public void ClearLaps() { }

	public virtual void FinishTimer() { }

	[CompilerGenerated]
	public int get_currentLapIndex() { }

	public int get_currentLapNumber() { }

	[CompilerGenerated]
	public List<Lap> get_laps() { }

	public UnityEvent get_onLapEvent() { }

	[CompilerGenerated]
	private TimeSpan get_previousLapTime() { }

	public Lap GetLap(int lapNumber) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void PauseTimer() { }

	public virtual void ResetTimer() { }

	public virtual void ResumeTimer() { }

	[CompilerGenerated]
	protected void set_currentLapIndex(int value) { }

	[CompilerGenerated]
	protected void set_laps(List<Lap> value) { }

	[CompilerGenerated]
	private void set_previousLapTime(TimeSpan value) { }

	protected virtual void SetEndTime() { }

	public virtual void StartTimer() { }

	public virtual void StopTimer() { }

	protected virtual void UpdateCurrentTime() { }

	public virtual void UpdateLabels() { }

}

