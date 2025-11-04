namespace Febucci.UI.Effects;

[CreateAssetMenu(fileName = "Vertex Curve Animation", menuName = "Text Animator/Animations/Special/Vertex Curve Animation")]
[EffectInfo(null, EffectCategory::All (3))]
[Preserve]
public sealed class VertexCurveAnimation : AnimationScriptableBase
{
	public TimeMode timeMode; //Field offset: 0x28
	[EmissionCurveProperty]
	public EmissionCurve emissionCurve; //Field offset: 0x40
	[SerializeField]
	private AnimationData[] animationPerVertexData; //Field offset: 0x48
	private float timeSpeed; //Field offset: 0x50
	private float weightMult; //Field offset: 0x54
	private Matrix4x4 matrix; //Field offset: 0x58
	private Vector3 offset; //Field offset: 0x98
	private Vector3 movement; //Field offset: 0xA4
	private Vector2 scale; //Field offset: 0xB0
	private Quaternion rot; //Field offset: 0xB8
	private Color32 color; //Field offset: 0xC8
	private float timePassed; //Field offset: 0xCC

	public AnimationData[] VertexData
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	public VertexCurveAnimation() { }

	public virtual void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public virtual bool CanApplyEffectTo(CharacterData character, TAnimCore animator) { }

	private void ClampVertexDataArray() { }

	public AnimationData[] get_VertexData() { }

	public virtual float GetMaxDuration() { }

	private void OnValidate() { }

	public virtual void ResetContext(TAnimCore animator) { }

	public void set_VertexData(AnimationData[] value) { }

	public virtual void SetModifier(ModifierInfo modifier) { }

}

