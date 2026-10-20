namespace Febucci.UI.Effects;

[CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Swing", fileName = "Swing Behavior")]
[DefaultValue("baseFrequency", 3.65)]
[DefaultValue("baseAmplitude", 22.74)]
[DefaultValue("baseWaveSize", 0.171)]
[EffectInfo("swing", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class SwingBehavior : BehaviorScriptableSine
{

	public SwingBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

}

