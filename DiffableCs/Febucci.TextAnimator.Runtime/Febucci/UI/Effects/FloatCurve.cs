namespace Febucci.UI.Effects;

public struct FloatCurve
{
	public bool enabled; //Field offset: 0x0
	private readonly float defaultAmplitude; //Field offset: 0x4
	public AnimationCurve weightOverTime; //Field offset: 0x8
	public float amplitude; //Field offset: 0x10
	public float waveSize; //Field offset: 0x14

	public FloatCurve(float amplitude, float waveSize, float defaultAmplitude) { }

	public float Evaluate(float passedTime, int charIndex) { }

}

