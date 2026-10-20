namespace Uncapped;

public class RuleEntry
{
	public T Input; //Field offset: 0x0
	public FuzzySetId SetId; //Field offset: 0x0
	public float A; //Field offset: 0x0
	public float B; //Field offset: 0x0
	public float C; //Field offset: 0x0
	public float D; //Field offset: 0x0
	public OperatorMode Operator; //Field offset: 0x0

	public uint InputAsIndex
	{
		 get { } //Length: 125
	}

	public RuleEntry`1() { }

	public uint get_InputAsIndex() { }

	private bool ShowCustomField() { }

}

