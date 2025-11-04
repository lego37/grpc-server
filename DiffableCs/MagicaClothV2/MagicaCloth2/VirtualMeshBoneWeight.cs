namespace MagicaCloth2;

public struct VirtualMeshBoneWeight
{
	public float4 weights; //Field offset: 0x0
	public int4 boneIndices; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 64
	}

	public bool IsValid
	{
		 get { } //Length: 15
	}

	public VirtualMeshBoneWeight(int4 boneIndices, float4 weights) { }

	public void AddWeight(int boneIndex, float weight) { }

	public void AddWeight(in VirtualMeshBoneWeight bw) { }

	public void AdjustWeight() { }

	public int get_Count() { }

	public bool get_IsValid() { }

	public virtual string ToString() { }

}

