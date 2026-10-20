namespace Uncapped;

public class MovingAverageFloat
{
	private float _total; //Field offset: 0x10
	private Single[] _samples; //Field offset: 0x18
	private int _nextIndex; //Field offset: 0x20
	private int _numSamples; //Field offset: 0x24

	public bool FilledAllSamples
	{
		 get { } //Length: 32
	}

	public int MaxSampleCount
	{
		 get { } //Length: 26
	}

	public MovingAverageFloat(int maxSamples) { }

	public void AddSample(float value) { }

	public bool get_FilledAllSamples() { }

	public int get_MaxSampleCount() { }

	public float GetMovingAverage() { }

	public void Reset() { }

}

