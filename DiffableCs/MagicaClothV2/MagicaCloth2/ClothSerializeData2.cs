namespace MagicaCloth2;

public class ClothSerializeData2 : IDataValidate, IValid
{
	[SerializeField]
	public SelectionData selectionData; //Field offset: 0x10

	public ClothSerializeData2() { }

	public override void DataValidate() { }

	public virtual int GetHashCode() { }

	public override bool IsValid() { }

}

