namespace Febucci.UI.Effects;

[CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Size", fileName = "Size Behavior")]
[EffectInfo("incr", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class SizeBehavior : BehaviorScriptableBase
{
	public float baseAmplitude; //Field offset: 0x28
	public float baseFrequency; //Field offset: 0x2C
	public float baseWaveSize; //Field offset: 0x30
	private float amplitude; //Field offset: 0x34
	private float frequency; //Field offset: 0x38
	private float waveSize; //Field offset: 0x3C

	public SizeBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

