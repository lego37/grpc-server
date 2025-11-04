namespace Febucci.UI.Effects;

[CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Shake", fileName = "Shake Behavior")]
[DefaultValue("baseAmplitude", 1.13)]
[DefaultValue("baseDelay", 0.1)]
[DefaultValue("baseWaveSize", 0.45)]
[EffectInfo("shake", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class ShakeBehavior : BehaviorScriptableBase
{
	public float baseAmplitude; //Field offset: 0x28
	public float baseDelay; //Field offset: 0x2C
	public float baseWaveSize; //Field offset: 0x30
	private float amplitude; //Field offset: 0x34
	private float delay; //Field offset: 0x38
	private float waveSize; //Field offset: 0x3C
	private int randIndex; //Field offset: 0x40
	private float timePassed; //Field offset: 0x44

	public ShakeBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	private void ClampValues() { }

	protected virtual void OnInitialize() { }

	private void OnValidate() { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

