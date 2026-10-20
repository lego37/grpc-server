namespace MagicaCloth2;

public class NormalAlignmentSettings : IValid, IDataValidate, ITransform
{
	internal enum AlignmentMode
	{
		None = 0,
		BoundingBoxCenter = 1,
		Transform = 2,
	}

	public AlignmentMode alignmentMode; //Field offset: 0x10
	public Transform adjustmentTransform; //Field offset: 0x18

	public NormalAlignmentSettings() { }

	public NormalAlignmentSettings Clone() { }

	public override void DataValidate() { }

	public virtual int GetHashCode() { }

	public override void GetUsedTransform(HashSet<Transform> transformSet) { }

	public override bool IsValid() { }

	public override void ReplaceTransform(Dictionary<Int32, Transform> replaceDict) { }

}

