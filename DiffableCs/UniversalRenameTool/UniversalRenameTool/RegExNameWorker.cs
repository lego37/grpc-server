namespace UniversalRenameTool;

public class RegExNameWorker : INameWorker
{
	private Regex _regex; //Field offset: 0x10

	public RegExNameWorker(string condition, bool ignoreCase) { }

	public override bool IsWantedName(string name) { }

	public override string Replace(string name, string replacer, int count) { }

}

