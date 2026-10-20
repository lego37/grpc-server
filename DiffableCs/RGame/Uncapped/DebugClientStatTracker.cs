namespace Uncapped;

public struct DebugClientStatTracker
{
	private int _numSamples; //Field offset: 0x0
	private float _total; //Field offset: 0x4

	public void AddSample(float value) { }

	public void Clear() { }

	public float GetAverage() { }

}

