namespace Febucci.UI.Effects;

public struct TimeMode
{
	public float startDelay; //Field offset: 0x0
	public bool useUniformTime; //Field offset: 0x4
	public float waveSize; //Field offset: 0x8
	public float timeSpeed; //Field offset: 0xC
	private float tempTime; //Field offset: 0x10

	public TimeMode(bool useUniformTime) { }

	public float GetTime(float animatorTime, float charTime, int charIndex) { }

}

