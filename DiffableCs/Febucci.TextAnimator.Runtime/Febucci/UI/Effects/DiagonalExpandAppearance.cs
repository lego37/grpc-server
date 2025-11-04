namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Diagonal Expand Appearance", menuName = "Text Animator/Animations/Appearances/Diagonal Expand")]
[EffectInfo("diagexp", EffectCategory::Appearances (2))]
[Preserve]
public sealed class DiagonalExpandAppearance : AppearanceScriptableBase
{
	public bool diagonalFromBttmLeft; //Field offset: 0x30
	private int targetA; //Field offset: 0x34
	private int targetB; //Field offset: 0x38
	private Vector3 middlePos; //Field offset: 0x3C
	private float pct; //Field offset: 0x48

	public DiagonalExpandAppearance() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

	private void UpdateOrientation() { }

}

