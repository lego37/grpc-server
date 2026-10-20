namespace Uncapped;

public class StreakData
{
	private int _streak; //Field offset: 0x10
	private float _lastTrigger; //Field offset: 0x14
	private float _coolDownTime; //Field offset: 0x18

	public int StreakCount
	{
		 get { } //Length: 135
	}

	public StreakData() { }

	public void DoStreak(float cooldown) { }

	public int get_StreakCount() { }

}

