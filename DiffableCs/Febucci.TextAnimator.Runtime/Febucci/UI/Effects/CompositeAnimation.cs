namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Composite Animation", menuName = "Text Animator/Animations/Special/Composite")]
[EffectInfo(null, EffectCategory::All (3))]
[Preserve]
public sealed class CompositeAnimation : AnimationScriptableBase
{
	public AnimationScriptableBase[] animations; //Field offset: 0x28

	public CompositeAnimation() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual bool CanApplyEffectTo(CharacterData character, TAnimCore animator) { }

	public virtual float GetMaxDuration() { }

	protected virtual void OnInitialize() { }

	private void OnValidate() { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

	private void ValidateArray() { }

}

