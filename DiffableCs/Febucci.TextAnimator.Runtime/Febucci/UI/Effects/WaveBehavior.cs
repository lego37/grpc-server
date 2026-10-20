namespace Febucci.UI.Effects;

[CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Wave", fileName = "Wave Behavior")]
[DefaultValue("baseAmplitude", 7.27)]
[DefaultValue("baseFrequency", 4)]
[DefaultValue("baseWaveSize", 0.4)]
[EffectInfo("wave", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class WaveBehavior : BehaviorScriptableSine
{

	public WaveBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

}

