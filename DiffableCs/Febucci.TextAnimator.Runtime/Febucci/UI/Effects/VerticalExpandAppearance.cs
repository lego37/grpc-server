namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Vertical Expand Appearance", menuName = "Text Animator/Animations/Appearances/Vertical Expand")]
[EffectInfo("vertexp", EffectCategory::Appearances (2))]
[Preserve]
public sealed class VerticalExpandAppearance : AppearanceScriptableBase
{
	public bool startsFromBottom; //Field offset: 0x30
	private int startA; //Field offset: 0x34
	private int targetA; //Field offset: 0x38
	private int startB; //Field offset: 0x3C
	private int targetB; //Field offset: 0x40
	private float pct; //Field offset: 0x44

	public VerticalExpandAppearance() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

	private void SetOrientation(bool fromBottom) { }

}

