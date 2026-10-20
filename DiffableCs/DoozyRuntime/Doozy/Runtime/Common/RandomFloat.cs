namespace Doozy.Runtime.Common;

public class RandomFloat
{
	[SerializeField]
	private float MIN; //Field offset: 0x10
	[SerializeField]
	private float MAX; //Field offset: 0x14
	[CompilerGenerated]
	private float <currentValue>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <previousValue>k__BackingField; //Field offset: 0x1C

	public private float currentValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float max
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float min
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public private float previousValue
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	private float random
	{
		private get { } //Length: 18
	}

	public float randomValue
	{
		 get { } //Length: 357
	}

	public RandomFloat(RandomFloat other) { }

	public RandomFloat() { }

	public RandomFloat(float minValue, float maxValue) { }

	[CompilerGenerated]
	public float get_currentValue() { }

	public float get_max() { }

	public float get_min() { }

	[CompilerGenerated]
	public float get_previousValue() { }

	private float get_random() { }

	public float get_randomValue() { }

	public void Reset(float minValue = 0, float maxValue = 1) { }

	[CompilerGenerated]
	private void set_currentValue(float value) { }

	public void set_max(float value) { }

	public void set_min(float value) { }

	[CompilerGenerated]
	private void set_previousValue(float value) { }

}

