namespace MagicaCloth2;

public struct AABB : IEquatable<AABB>
{
	public float3 Min; //Field offset: 0x0
	public float3 Max; //Field offset: 0xC

	public float3 Center
	{
		 get { } //Length: 110
	}

	public float3 Extents
	{
		 get { } //Length: 90
	}

	public float3 HalfExtents
	{
		 get { } //Length: 110
	}

	public bool IsValid
	{
		 get { } //Length: 82
	}

	public float MaxSideLength
	{
		 get { } //Length: 126
	}

	public float SurfaceArea
	{
		 get { } //Length: 91
	}

	public AABB(in float3 min, in float3 max) { }

	public bool Contains(in float3 point) { }

	public bool Contains(in AABB aabb) { }

	public static AABB CreateFromCenterAndExtents(float3 center, float3 extents) { }

	public static AABB CreateFromCenterAndHalfExtents(float3 center, float3 halfExtents) { }

	public void Encapsulate(in float3 point) { }

	public void Encapsulate(in AABB aabb) { }

	public override bool Equals(AABB other) { }

	public void Expand(float signedDistance) { }

	public float3 get_Center() { }

	public float3 get_Extents() { }

	public float3 get_HalfExtents() { }

	public bool get_IsValid() { }

	public float get_MaxSideLength() { }

	public float get_SurfaceArea() { }

	public bool Overlaps(in AABB aabb) { }

	public virtual string ToString() { }

	public void Transform(in float4x4 toM) { }

}

