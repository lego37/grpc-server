namespace Uncapped;

public class SeasonSource : IntegerElement<SeasonSource, SeasonTable>
{
	[SerializeField]
	private string _name; //Field offset: 0x18
	[SerializeField]
	private SeasonDefinition _seasonDefinition; //Field offset: 0x20

	public SeasonDefinition SeasonDefinition
	{
		 get { } //Length: 5
	}

	public SeasonSource() { }

	public SeasonDefinition get_SeasonDefinition() { }

	public virtual string GetName() { }

	public SeasonConfig ToProto() { }

}

