namespace Uncapped;

public class ProgressionItem : IntegerElement<ProgressionItem, ProgressionTable>
{
	[SerializeField]
	private ProgressionDefinition _definition; //Field offset: 0x18

	public ProgressionDefinition Definition
	{
		 get { } //Length: 5
	}

	private string Name
	{
		private get { } //Length: 20
	}

	public ProgressionItem() { }

	public ProgressionDefinition get_Definition() { }

	private string get_Name() { }

	public virtual string GetName() { }

}

