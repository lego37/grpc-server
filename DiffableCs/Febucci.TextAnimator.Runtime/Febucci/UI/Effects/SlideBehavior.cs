namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Slide Behavior", menuName = "Text Animator/Animations/Behaviors/Slide")]
[DefaultValue("baseAmplitude", 5)]
[DefaultValue("baseFrequency", 3)]
[DefaultValue("baseWaveSize", 0)]
[EffectInfo("slide", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class SlideBehavior : BehaviorScriptableSine
{
	private float sin; //Field offset: 0x40

	public SlideBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

}

