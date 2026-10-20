namespace UniversalRenameTool;

public interface INameWorker
{

	public bool IsWantedName(string name) { }

	public string Replace(string name, string replacer, int count) { }

}

