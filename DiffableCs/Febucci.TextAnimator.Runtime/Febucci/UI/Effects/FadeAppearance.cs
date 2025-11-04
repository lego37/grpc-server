namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Fade Appearance", menuName = "Text Animator/Animations/Appearances/Fade")]
[EffectInfo("fade", EffectCategory::Appearances (2))]
[Preserve]
public sealed class FadeAppearance : AppearanceScriptableBase
{
	private Color32 temp; //Field offset: 0x30

	public FadeAppearance() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

}

