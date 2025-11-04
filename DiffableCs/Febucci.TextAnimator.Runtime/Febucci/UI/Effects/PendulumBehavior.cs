namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Pendulum Behavior", menuName = "Text Animator/Animations/Behaviors/Pendulum")]
[DefaultValue("baseAmplitude", 24.7)]
[DefaultValue("baseFrequency", 3.1)]
[DefaultValue("baseWaveSize", 0.2)]
[EffectInfo("pend", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class PendulumBehavior : BehaviorScriptableSine
{
	public bool anchorBottom; //Field offset: 0x40
	private int targetVertex1; //Field offset: 0x44
	private int targetVertex2; //Field offset: 0x48

	public PendulumBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

}

