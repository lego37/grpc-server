namespace UniversalRenameTool;

public class SimpleNameWorker : INameWorker
{
	private string _condition; //Field offset: 0x10
	private bool _ignoreCase; //Field offset: 0x18

	public SimpleNameWorker(string condition, bool ignoreCase) { }

	public override bool IsWantedName(string name) { }

	public override string Replace(string name, string replacer, int count) { }

	private string ReplaceWithCount(string name, string replacer, int count) { }

}

