namespace Uncapped;

public class ValidationTracker
{
	private Lazy<String> _errorText; //Field offset: 0x10
	private Lazy<String> _warningText; //Field offset: 0x18
	private readonly List<String> _errors; //Field offset: 0x20
	private readonly List<String> _warnings; //Field offset: 0x28

	public string Errors
	{
		 get { } //Length: 73
	}

	public bool HasErrors
	{
		 get { } //Length: 69
	}

	public bool HasWarnings
	{
		 get { } //Length: 69
	}

	public string Warnings
	{
		 get { } //Length: 73
	}

	public ValidationTracker() { }

	[CompilerGenerated]
	private string <Clear>b__9_0() { }

	[CompilerGenerated]
	private string <Clear>b__9_1() { }

	[CompilerGenerated]
	internal static string <Clear>g__Join|9_2(List<String> list) { }

	public void AddError(string error) { }

	public void AddWarning(string warning) { }

	public void Clear() { }

	public string get_Errors() { }

	public bool get_HasErrors() { }

	public bool get_HasWarnings() { }

	public string get_Warnings() { }

}

