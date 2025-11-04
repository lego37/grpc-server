namespace Uncapped;

public class AbilityPresentationElement : IntegerElement<AbilityPresentationElement, AbilityPresentationTable>
{
	public Sprite Icon; //Field offset: 0x18

	public string Name
	{
		 get { } //Length: 20
	}

	public AbilityPresentationElement() { }

	public string get_Name() { }

	public virtual string GetName() { }

}

