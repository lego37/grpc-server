namespace CommandTerminal;

public class CommandLog
{
	private Queue<LogItem> _displayLogs; //Field offset: 0x10
	private Queue<LogItem> _bufferedLogs; //Field offset: 0x18
	private int max_items; //Field offset: 0x20
	private Mutex _bufferMutex; //Field offset: 0x28

	public Queue<LogItem> DisplayLogs
	{
		 get { } //Length: 5
	}

	public CommandLog(int max_items) { }

	public void Clear() { }

	public Queue<LogItem> get_DisplayLogs() { }

	public void HandleLog(string message, TerminalLogType type) { }

	public void HandleLog(string message, string stack_trace, TerminalLogType type) { }

	public bool UpdateDisplayLogs() { }

}

