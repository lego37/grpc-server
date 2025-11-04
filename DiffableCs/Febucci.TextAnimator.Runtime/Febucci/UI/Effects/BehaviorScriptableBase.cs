namespace Febucci.UI.Effects;

public abstract class BehaviorScriptableBase : AnimationScriptableBase
{

	protected BehaviorScriptableBase() { }

	public virtual bool CanApplyEffectTo(CharacterData character, TAnimCore animator) { }

	public virtual float GetMaxDuration() { }

}

