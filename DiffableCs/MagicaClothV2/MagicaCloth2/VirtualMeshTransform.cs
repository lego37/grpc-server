namespace MagicaCloth2;

public struct VirtualMeshTransform
{
	public FixedString32Bytes name; //Field offset: 0x0
	public int index; //Field offset: 0x20
	public float4x4 localToWorldMatrix; //Field offset: 0x24
	public float4x4 worldToLocalMatrix; //Field offset: 0x64
	public int parentIndex; //Field offset: 0xA4

	public static VirtualMeshTransform Origin
	{
		 get { } //Length: 346
	}

	public VirtualMeshTransform(Transform t) { }

	public VirtualMeshTransform(Transform t, int index) { }

	public VirtualMeshTransform Clone() { }

	public static VirtualMeshTransform get_Origin() { }

	public virtual int GetHashCode() { }

	public float3 InverseTransformDirection(float3 dir) { }

	public float3 InverseTransformPoint(float3 pos) { }

	public quaternion InverseTransformRotation(quaternion rot) { }

	public float3 InverseTransformVector(float3 vec) { }

	public VirtualMeshTransform Transform(in VirtualMeshTransform to) { }

	public float3 TransformDirection(float3 dir) { }

	public float3 TransformPoint(float3 pos) { }

	public float3 TransformVector(float3 vec) { }

	public void Update(Transform t) { }

}

