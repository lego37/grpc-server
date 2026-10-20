namespace MagicaCloth2;

public class ReductionSettings : IDataValidate
{
	[Range(0, 0.2)]
	public float simpleDistance; //Field offset: 0x10
	[Range(0, 0.2)]
	public float shapeDistance; //Field offset: 0x14

	public bool IsEnabled
	{
		 get { } //Length: 3
	}

	public ReductionSettings() { }

	public ReductionSettings Clone() { }

	public override void DataValidate() { }

	public bool get_IsEnabled() { }

	public virtual int GetHashCode() { }

	public float GetMaxConnectionDistance() { }

	public virtual string ToString() { }

}

