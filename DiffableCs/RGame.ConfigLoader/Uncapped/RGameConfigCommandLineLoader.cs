namespace Uncapped;

public class RGameConfigCommandLineLoader : IReaderWriter
{
	private static RGameConfigCommandLineLoader InstanceInternal; //Field offset: 0x0
	private Dictionary<String, String> _variableArgsTable; //Field offset: 0x10
	private String[] _args; //Field offset: 0x18

	public static RGameConfigCommandLineLoader Instance
	{
		 get { } //Length: 183
	}

	private override IDType Uncapped.VariableRegister.IReaderWriter.ID
	{
		private get { } //Length: 6
	}

	public RGameConfigCommandLineLoader() { }

	public static RGameConfigCommandLineLoader get_Instance() { }

	public override bool Load() { }

	private void ParseAliases() { }

	private Dictionary<String, String> ParseVariableArguments() { }

	private void ReadVariables() { }

	public static void RegisterReaderWriter() { }

	public void ResetUserConfig() { }

	public override void Save(bool _) { }

	private override IDType Uncapped.VariableRegister.IReaderWriter.get_ID() { }

}

