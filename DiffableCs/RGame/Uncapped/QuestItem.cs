namespace Uncapped;

public class QuestItem : IntegerElement<QuestItem, QuestTable>
{
	[SerializeField]
	private QuestDefinition _definition; //Field offset: 0x18

	public QuestDefinition Definition
	{
		 get { } //Length: 5
	}

	private string Name
	{
		private get { } //Length: 20
	}

	public QuestItem() { }

	public QuestDefinition get_Definition() { }

	private string get_Name() { }

	public virtual string GetName() { }

	public QuestConfig ToProto() { }

}

