namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/NonDrawingGraphic")]
[RequireComponent(typeof(CanvasRenderer))]
public class NonDrawingGraphic : MaskableGraphic
{

	public NonDrawingGraphic() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public virtual void SetMaterialDirty() { }

	public virtual void SetVerticesDirty() { }

}

