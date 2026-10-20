namespace UnityEngine.UI.Extensions;

public class ShineEffect : MaskableGraphic
{
	[SerializeField]
	private float yoffset; //Field offset: 0xE0
	[SerializeField]
	private float width; //Field offset: 0xE4

	public float Width
	{
		 get { } //Length: 9
		 set { } //Length: 52
	}

	public float Yoffset
	{
		 get { } //Length: 9
		 set { } //Length: 52
	}

	public ShineEffect() { }

	public float get_Width() { }

	public float get_Yoffset() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void set_Width(float value) { }

	public void set_Yoffset(float value) { }

	public void Triangulate(VertexHelper vh) { }

}

