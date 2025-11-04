namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Bounce", menuName = "Text Animator/Animations/Behaviors/Bounce")]
[DefaultValue("baseFrequency", 1)]
[DefaultValue("baseAmplitude", 13.19)]
[DefaultValue("baseWaveSize", 0.2)]
[EffectInfo("bounce", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class BounceBehavior : BehaviorScriptableSine
{

	public BounceBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	private float BounceTween(float t) { }

}

