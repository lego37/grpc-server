namespace Febucci.UI.Effects;

[CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Dangle", fileName = "Dangle Behavior")]
[DefaultValue("baseWaveSize", 0.306)]
[DefaultValue("baseFrequency", 3.37)]
[DefaultValue("baseAmplitude", 7.87)]
[EffectInfo("dangle", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class DangleBehavior : BehaviorScriptableSine
{
	public bool anchorBottom; //Field offset: 0x40
	private float sin; //Field offset: 0x44
	private int targetIndex1; //Field offset: 0x48
	private int targetIndex2; //Field offset: 0x4C

	public DangleBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

}

