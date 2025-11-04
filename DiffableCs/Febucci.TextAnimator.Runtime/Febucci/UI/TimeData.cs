namespace Febucci.UI;

public struct TimeData
{
	[CompilerGenerated]
	private float <timeSinceStart>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private float <deltaTime>k__BackingField; //Field offset: 0x4

	public private float deltaTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float timeSinceStart
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public float get_deltaTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_timeSinceStart() { }

	internal void IncreaseTime() { }

	public void RestartTime() { }

	[CompilerGenerated]
	private void set_deltaTime(float value) { }

	[CompilerGenerated]
	private void set_timeSinceStart(float value) { }

	internal void UpdateDeltaTime(float deltaTime) { }

}

