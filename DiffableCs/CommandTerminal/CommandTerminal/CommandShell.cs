namespace CommandTerminal;

internal class CommandShell
{
	private Dictionary<String, CommandInfo> commands; //Field offset: 0x10
	private Dictionary<String, CommandArg> variables; //Field offset: 0x18
	private List<CommandArg> arguments; //Field offset: 0x20
	[CompilerGenerated]
	private string <IssuedErrorMessage>k__BackingField; //Field offset: 0x28

	public Dictionary<String, CommandInfo> Commands
	{
		 get { } //Length: 5
	}

	public private string IssuedErrorMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Dictionary<String, CommandArg> Variables
	{
		 get { } //Length: 5
	}

	public CommandShell() { }

	public void AddCommand(string name, Action<CommandArg[]> proc, int min_args = 0, int max_args = -1, string help = "", string hint = null, CommandAutocomplete[] argument_autocompletes = null, bool is_autocomplete_repeatable = false) { }

	public void AddCommand(string name, CommandInfo info) { }

	private CommandInfo CommandFromParamInfo(ParameterInfo[] parameters, string help) { }

	public CommandArg EatArgument(ref string s) { }

	public Dictionary<String, CommandInfo> get_Commands() { }

	[CompilerGenerated]
	public string get_IssuedErrorMessage() { }

	public Dictionary<String, CommandArg> get_Variables() { }

	public CommandArg GetVariable(string name) { }

	private void HandleRejectedCommands(Dictionary<String, CommandInfo> rejected_commands) { }

	private string InferCommandName(string method_name) { }

	private string InferFrontCommandName(string method_name) { }

	public void IssueErrorMessage(string format, Object[] message) { }

	public void RegisterCommands() { }

	public void RunCommand(string line) { }

	public void RunCommand(string command_name, CommandArg[] arguments) { }

	[CompilerGenerated]
	private void set_IssuedErrorMessage(string value) { }

	public void SetVariable(string name, CommandArg value) { }

	public void SetVariable(string name, string value) { }

}

