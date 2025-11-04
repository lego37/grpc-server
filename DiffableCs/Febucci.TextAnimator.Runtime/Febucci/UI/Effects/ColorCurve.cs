namespace Febucci.UI.Effects;

public struct ColorCurve
{
	public bool enabled; //Field offset: 0x0
	public Gradient colorOverTime; //Field offset: 0x8
	public float waveSize; //Field offset: 0x10
	public float duration; //Field offset: 0x14

	public ColorCurve(float waveSize) { }

	public Color32 Evaluate(float time, int charIndex) { }

}

