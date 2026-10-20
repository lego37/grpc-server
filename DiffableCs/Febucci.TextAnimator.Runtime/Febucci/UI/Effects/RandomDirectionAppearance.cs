namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "RandomDir Appearance", menuName = "Text Animator/Animations/Appearances/Random Direction")]
[EffectInfo("rdir", EffectCategory::Appearances (2))]
[Preserve]
public sealed class RandomDirectionAppearance : AppearanceScriptableBase
{
	public float baseAmount; //Field offset: 0x30
	private float amount; //Field offset: 0x34
	private Vector3[] directions; //Field offset: 0x38

	public RandomDirectionAppearance() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	protected virtual void OnInitialize() { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

