namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Size Appearance", menuName = "Text Animator/Animations/Appearances/Size")]
[EffectInfo("size", EffectCategory::Appearances (2))]
[Preserve]
public sealed class SizeAppearance : AppearanceScriptableBase
{
	private float amplitude; //Field offset: 0x30
	public float baseAmplitude; //Field offset: 0x34

	public SizeAppearance() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

