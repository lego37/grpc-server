namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Fade Behavior", menuName = "Text Animator/Animations/Behaviors/Fade")]
[EffectInfo("fade", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class FadeBehavior : BehaviorScriptableBase
{
	private Color32 temp; //Field offset: 0x28
	public float baseSpeed; //Field offset: 0x2C
	public float baseDelay; //Field offset: 0x30
	private float delay; //Field offset: 0x34
	private float timeToShow; //Field offset: 0x38

	public FadeBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

	private void SetTimeToShow(float speed) { }

}

