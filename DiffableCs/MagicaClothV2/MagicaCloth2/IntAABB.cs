namespace MagicaCloth2;

public struct IntAABB : IEquatable<IntAABB>
{
	public int3 Min; //Field offset: 0x0
	public int3 Max; //Field offset: 0xC

	public int3 Center
	{
		 get { } //Length: 152
	}

	public int3 Extents
	{
		 get { } //Length: 116
	}

	public bool IsValid
	{
		 get { } //Length: 107
	}

	public IntAABB(int3 min, int3 max) { }

	public bool Contains(int3 point) { }

	public bool Contains(IntAABB aabb) { }

	public void Encapsulate(IntAABB aabb) { }

	public void Encapsulate(int3 point) { }

	public override bool Equals(IntAABB other) { }

	public void Expand(int signedDistance) { }

	public int3 get_Center() { }

	public int3 get_Extents() { }

	public bool get_IsValid() { }

	public bool Overlaps(IntAABB aabb) { }

	public virtual string ToString() { }

}

