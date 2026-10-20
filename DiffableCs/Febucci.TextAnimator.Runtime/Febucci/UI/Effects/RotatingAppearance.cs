namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Rotating Appearance", menuName = "Text Animator/Animations/Appearances/Rotating")]
[DefaultValue("baseDuration", 0.7)]
[EffectInfo("rot", EffectCategory::Appearances (2))]
[Preserve]
public sealed class RotatingAppearance : AppearanceScriptableBase
{
	public float baseTargetAngle; //Field offset: 0x30
	private float targetAngle; //Field offset: 0x34

	public RotatingAppearance() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

