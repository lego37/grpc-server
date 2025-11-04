namespace MagicaCloth2;

public class TransformRecord : IValid, ITransform
{
	public Transform transform; //Field offset: 0x10
	public int id; //Field offset: 0x18
	public Vector3 localPosition; //Field offset: 0x1C
	public Quaternion localRotation; //Field offset: 0x28
	public Vector3 position; //Field offset: 0x38
	public Quaternion rotation; //Field offset: 0x44
	public Vector3 scale; //Field offset: 0x54
	public Matrix4x4 localToWorldMatrix; //Field offset: 0x60
	public Matrix4x4 worldToLocalMatrix; //Field offset: 0xA0
	public int pid; //Field offset: 0xE0

	public TransformRecord(Transform t) { }

	public override void GetUsedTransform(HashSet<Transform> transformSet) { }

	public Vector3 InverseTransformDirection(Vector3 dir) { }

	public override bool IsValid() { }

	public override void ReplaceTransform(Dictionary<Int32, Transform> replaceDict) { }

}

