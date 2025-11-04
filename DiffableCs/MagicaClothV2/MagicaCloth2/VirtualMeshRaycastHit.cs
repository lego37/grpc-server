namespace MagicaCloth2;

public struct VirtualMeshRaycastHit : IComparable<VirtualMeshRaycastHit>, IValid
{
	public VirtualMeshPrimitive type; //Field offset: 0x0
	public int index; //Field offset: 0x4
	public float3 position; //Field offset: 0x8
	public float3 normal; //Field offset: 0x14
	public float distance; //Field offset: 0x20

	public override int CompareTo(VirtualMeshRaycastHit other) { }

	public override bool IsValid() { }

	public virtual string ToString() { }

}

