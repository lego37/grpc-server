namespace Febucci.UI.Effects;

[CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Rainbow", fileName = "Rainbow Behavior")]
[EffectInfo("rainb", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class RainbowBehavior : BehaviorScriptableBase
{
	public float baseFrequency; //Field offset: 0x28
	public float baseWaveSize; //Field offset: 0x2C
	private float frequency; //Field offset: 0x30
	private float waveSize; //Field offset: 0x34
	private Color32 temp; //Field offset: 0x38

	public RainbowBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

