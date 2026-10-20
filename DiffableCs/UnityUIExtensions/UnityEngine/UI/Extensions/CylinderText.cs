namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Cylinder Text")]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(TMP_Text))]
public class CylinderText : BaseMeshEffect
{
	public float radius; //Field offset: 0x28

	public CylinderText() { }

	protected virtual void Awake() { }

	public virtual void ModifyMesh(VertexHelper vh) { }

	protected virtual void OnEnable() { }

}

