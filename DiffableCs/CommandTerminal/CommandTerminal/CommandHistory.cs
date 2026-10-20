namespace CommandTerminal;

public class CommandHistory
{
	private List<String> history; //Field offset: 0x10
	private int position; //Field offset: 0x18

	public CommandHistory() { }

	public void Clear() { }

	public string Next() { }

	public string Previous() { }

	public void Push(string command_string) { }

}

