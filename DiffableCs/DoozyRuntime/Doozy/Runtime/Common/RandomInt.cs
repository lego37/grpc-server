namespace Doozy.Runtime.Common;

public class RandomInt
{
	[SerializeField]
	private int MIN; //Field offset: 0x10
	[SerializeField]
	private int MAX; //Field offset: 0x14
	[CompilerGenerated]
	private int <currentValue>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <previousValue>k__BackingField; //Field offset: 0x1C

	public private int currentValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int max
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int min
	{
		 get { } //Length: 112
		 set { } //Length: 876
	}

	public private int previousValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private int random
	{
		private get { } //Length: 92
	}

	public int randomValue
	{
		 get { } //Length: 228
	}

	public RandomInt(RandomInt other) { }

	public RandomInt() { }

	public RandomInt(int minValue, int maxValue) { }

	[CompilerGenerated]
	public int get_currentValue() { }

	public int get_max() { }

	public int get_min() { }

	[CompilerGenerated]
	public int get_previousValue() { }

	private int get_random() { }

	public int get_randomValue() { }

	public void Reset(int minValue = 0, int maxValue = 1) { }

	[CompilerGenerated]
	private void set_currentValue(int value) { }

	public void set_max(int value) { }

	public void set_min(int value) { }

	[CompilerGenerated]
	private void set_previousValue(int value) { }

}

