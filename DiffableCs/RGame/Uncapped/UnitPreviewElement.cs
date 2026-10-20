namespace Uncapped;

public class UnitPreviewElement : IntegerElement<UnitPreviewElement, UnitPreviewTable>
{
	public Sprite Sprite; //Field offset: 0x18

	public string Name
	{
		 get { } //Length: 20
	}

	public UnitPreviewElement() { }

	public string get_Name() { }

	public virtual string GetName() { }

}

