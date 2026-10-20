namespace Febucci.UI.Effects;

[CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Rotation", fileName = "Rotation Behavior")]
[EffectInfo("rot", EffectCategory::Behaviors (1))]
[Preserve]
public sealed class RotationBehavior : BehaviorScriptableBase
{
	public float baseRotSpeed; //Field offset: 0x28
	public float baseDiffBetweenChars; //Field offset: 0x2C
	private float angleSpeed; //Field offset: 0x30
	private float angleDiffBetweenChars; //Field offset: 0x34

	public RotationBehavior() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

