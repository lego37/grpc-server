namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Horizontal Expand Appearance", menuName = "Text Animator/Animations/Appearances/Horizontal Expand")]
[EffectInfo("horiexp", EffectCategory::Appearances (2))]
[Preserve]
public sealed class HorizontalExpandAppearance : AppearanceScriptableBase
{
	internal enum ExpType
	{
		Left = 0,
		Middle = 1,
		Right = 2,
	}

	public ExpType type; //Field offset: 0x30
	private Vector2 startTop; //Field offset: 0x34
	private Vector2 startBot; //Field offset: 0x3C
	private float pct; //Field offset: 0x44

	public HorizontalExpandAppearance() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

