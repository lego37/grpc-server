namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Offset Appearance", menuName = "Text Animator/Animations/Appearances/Offset")]
[EffectInfo("offset", EffectCategory::Appearances (2))]
[Preserve]
public sealed class OffsetAppearance : AppearanceScriptableBase
{
	public float baseAmount; //Field offset: 0x30
	private float amount; //Field offset: 0x34
	public Vector2 baseDirection; //Field offset: 0x38

	public OffsetAppearance() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

