namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/Diamond Graph")]
public class DiamondGraph : UIPrimitiveBase
{
	[SerializeField]
	private float m_a; //Field offset: 0x108
	[SerializeField]
	private float m_b; //Field offset: 0x10C
	[SerializeField]
	private float m_c; //Field offset: 0x110
	[SerializeField]
	private float m_d; //Field offset: 0x114

	public float A
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public float B
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public float C
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public float D
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public DiamondGraph() { }

	public float get_A() { }

	public float get_B() { }

	public float get_C() { }

	public float get_D() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void set_A(float value) { }

	public void set_B(float value) { }

	public void set_C(float value) { }

	public void set_D(float value) { }

}

