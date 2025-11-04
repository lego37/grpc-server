namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Curved Text")]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(TMP_Text))]
public class CurvedText : BaseMeshEffect
{
	[SerializeField]
	private AnimationCurve _curveForText; //Field offset: 0x28
	[SerializeField]
	private float _curveMultiplier; //Field offset: 0x30
	private RectTransform rectTrans; //Field offset: 0x38

	public AnimationCurve CurveForText
	{
		 get { } //Length: 5
		 set { } //Length: 125
	}

	public float CurveMultiplier
	{
		 get { } //Length: 6
		 set { } //Length: 50
	}

	public CurvedText() { }

	protected virtual void Awake() { }

	public AnimationCurve get_CurveForText() { }

	public float get_CurveMultiplier() { }

	public virtual void ModifyMesh(VertexHelper vh) { }

	protected virtual void OnEnable() { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public void set_CurveForText(AnimationCurve value) { }

	public void set_CurveMultiplier(float value) { }

}

