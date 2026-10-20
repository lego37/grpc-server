namespace Febucci.UI.Effects;

[CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Wiggle", fileName = "Wiggle Behavior")]
[DefaultValue("baseWaveSize", 0.551)]
[DefaultValue("baseFrequency", 7.82)]
[DefaultValue("baseAmplitude", 4.74)]
[EffectInfo("wiggle", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class WiggleBehavior : BehaviorScriptableSine
{
	private const int maxDirections = 23; //Field offset: 0x0
	private Vector3[] directions; //Field offset: 0x40
	private int indexCache; //Field offset: 0x48

	public WiggleBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	protected virtual void OnInitialize() { }

}

