namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Uniform Curve Animation", menuName = "Text Animator/Animations/Special/Uniform Curve")]
[EffectInfo(null, EffectCategory::All (3))]
[Preserve]
public sealed class UniformCurveAnimation : AnimationScriptableBase
{
	public TimeMode timeMode; //Field offset: 0x28
	[EmissionCurveProperty]
	public EmissionCurve emissionCurve; //Field offset: 0x40
	public AnimationData animationData; //Field offset: 0x48
	private float weightMult; //Field offset: 0x50
	private float timeSpeed; //Field offset: 0x54
	private bool hasTransformEffects; //Field offset: 0x58
	private float timePassed; //Field offset: 0x5C

	public UniformCurveAnimation() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual bool CanApplyEffectTo(CharacterData character, TAnimCore animator) { }

	public virtual float GetMaxDuration() { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

