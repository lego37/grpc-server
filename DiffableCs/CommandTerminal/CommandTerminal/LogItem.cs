namespace CommandTerminal;

public struct LogItem
{
	public TerminalLogType type; //Field offset: 0x0
	public string message; //Field offset: 0x8
	public string stack_trace; //Field offset: 0x10

}

