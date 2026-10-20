namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Core\\Utilities\\GeometryUtils.cs")]
internal struct OrientedBBox
{
	public Vector3 right; //Field offset: 0x0
	public float extentX; //Field offset: 0xC
	public Vector3 up; //Field offset: 0x10
	public float extentY; //Field offset: 0x1C
	public Vector3 center; //Field offset: 0x20
	public float extentZ; //Field offset: 0x2C

	public Vector3 forward
	{
		 get { } //Length: 167
	}

	public OrientedBBox(Matrix4x4 trs) { }

	public Vector3 get_forward() { }

}

