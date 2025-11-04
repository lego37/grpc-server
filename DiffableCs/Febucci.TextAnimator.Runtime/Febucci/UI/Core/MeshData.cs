namespace Febucci.UI.Core;

public struct MeshData : IEquatable<MeshData>
{
	public Vector3[] positions; //Field offset: 0x0
	public Color32[] colors; //Field offset: 0x8

	public override bool Equals(MeshData other) { }

	public virtual string ToString() { }

}

