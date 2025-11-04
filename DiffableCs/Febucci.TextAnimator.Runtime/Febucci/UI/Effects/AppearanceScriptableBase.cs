namespace Febucci.UI.Effects;

public abstract class AppearanceScriptableBase : AnimationScriptableBase
{
	public float baseDuration; //Field offset: 0x28
	protected float duration; //Field offset: 0x2C

	protected AppearanceScriptableBase() { }

	public virtual bool CanApplyEffectTo(CharacterData character, TAnimCore animator) { }

	public virtual float GetMaxDuration() { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

