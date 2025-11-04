namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Composite With Emission", menuName = "Text Animator/Animations/Special/Composite With Emission")]
[EffectInfo(null, EffectCategory::All (3))]
[Preserve]
public sealed class CompositeWithEmission : AnimationScriptableBase
{
	public TimeMode timeMode; //Field offset: 0x28
	[EmissionCurveProperty]
	public EmissionCurve emissionCurve; //Field offset: 0x40
	public AnimationScriptableBase[] animations; //Field offset: 0x48
	private MeshData prev; //Field offset: 0x50

	public CompositeWithEmission() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual bool CanApplyEffectTo(CharacterData character, TAnimCore animator) { }

	public virtual float GetMaxDuration() { }

	protected virtual void OnInitialize() { }

	private void OnValidate() { }

	public virtual void ResetContext(TAnimCore animator) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

	private void ValidateArray() { }

}

