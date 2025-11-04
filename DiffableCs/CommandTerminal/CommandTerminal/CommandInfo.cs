namespace CommandTerminal;

public struct CommandInfo
{
	public Action<CommandArg[]> proc; //Field offset: 0x0
	public int max_arg_count; //Field offset: 0x8
	public int min_arg_count; //Field offset: 0xC
	public string help; //Field offset: 0x10
	public string hint; //Field offset: 0x18
	public CommandAutocomplete[] argument_autocompletes; //Field offset: 0x20
	public bool has_repeatable_autocomplete; //Field offset: 0x28

}

