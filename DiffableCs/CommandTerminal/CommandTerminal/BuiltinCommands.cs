namespace CommandTerminal;

public static class BuiltinCommands
{

	[RegisterCommand(null, Help = "Clear the command console", MaxArgCount = 0)]
	private static void CommandClear(CommandArg[] args) { }

	[RegisterCommand(null, Help = "Display help information about a command", MaxArgCount = 1)]
	private static void CommandHelp(CommandArg[] args) { }

	[RegisterCommand(null, Help = "No operation")]
	private static void CommandNoop(CommandArg[] args) { }

	[RegisterCommand(null, Help = "Output message")]
	private static void CommandPrint(CommandArg[] args) { }

	[RegisterCommand(null, Help = "Quit running application", MaxArgCount = 0)]
	private static void CommandQuit(CommandArg[] args) { }

	[RegisterCommand(null, Help = "List all variables or set a variable value")]
	private static void CommandSet(CommandArg[] args) { }

	[RegisterCommand(null, Help = "Time the execution of a command", MinArgCount = 1)]
	private static void CommandTime(CommandArg[] args) { }

	private static string JoinArguments(CommandArg[] args, int start = 0) { }

}

