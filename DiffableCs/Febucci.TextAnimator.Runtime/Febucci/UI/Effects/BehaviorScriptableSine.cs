namespace Febucci.UI.Effects;

public abstract class BehaviorScriptableSine : BehaviorScriptableBase
{
	public float baseAmplitude; //Field offset: 0x28
	public float baseFrequency; //Field offset: 0x2C
	[Range(0, 1)]
	public float baseWaveSize; //Field offset: 0x30
	protected float amplitude; //Field offset: 0x34
	protected float frequency; //Field offset: 0x38
	protected float waveSize; //Field offset: 0x3C

	protected BehaviorScriptableSine() { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

