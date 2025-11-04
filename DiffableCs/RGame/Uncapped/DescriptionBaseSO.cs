namespace Uncapped;

public class DescriptionBaseSO : ScriptableObject
{
	public string DisplayName; //Field offset: 0x18
	[TextArea]
	public string Description; //Field offset: 0x20

	public DescriptionBaseSO() { }

}

