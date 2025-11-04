namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Flippable")]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Graphic))]
public class UIFlippable : BaseMeshEffect
{
	[SerializeField]
	private bool m_Horizontal; //Field offset: 0x28
	[SerializeField]
	private bool m_Veritical; //Field offset: 0x29

	public bool horizontal
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool vertical
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public UIFlippable() { }

	public bool get_horizontal() { }

	public bool get_vertical() { }

	public virtual void ModifyMesh(VertexHelper verts) { }

	public void set_horizontal(bool value) { }

	public void set_vertical(bool value) { }

}

