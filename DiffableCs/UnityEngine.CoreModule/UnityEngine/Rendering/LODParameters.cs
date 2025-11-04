namespace UnityEngine.Rendering;

public struct LODParameters : IEquatable<LODParameters>
{
	private int m_IsOrthographic; //Field offset: 0x0
	private Vector3 m_CameraPosition; //Field offset: 0x4
	private float m_FieldOfView; //Field offset: 0x10
	private float m_OrthoSize; //Field offset: 0x14
	private int m_CameraPixelHeight; //Field offset: 0x18

	public int cameraPixelHeight
	{
		 set { } //Length: 4
	}

	public Vector3 cameraPosition
	{
		 set { } //Length: 16
	}

	public float fieldOfView
	{
		 set { } //Length: 6
	}

	public bool isOrthographic
	{
		 set { } //Length: 83
	}

	public float orthoSize
	{
		 set { } //Length: 6
	}

	public override bool Equals(LODParameters other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public void set_cameraPixelHeight(int value) { }

	public void set_cameraPosition(Vector3 value) { }

	public void set_fieldOfView(float value) { }

	public void set_isOrthographic(bool value) { }

	public void set_orthoSize(float value) { }

}

