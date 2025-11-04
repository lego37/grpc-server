namespace Doozy.Runtime.Common;

public class CategoryNameItem
{
	public const string k_DefaultCategory = "None"; //Field offset: 0x0
	public const string k_DefaultName = "None"; //Field offset: 0x0
	[SerializeField]
	private string Category; //Field offset: 0x10
	[SerializeField]
	private string Name; //Field offset: 0x18

	public string category
	{
		 get { } //Length: 5
	}

	public string name
	{
		 get { } //Length: 5
	}

	public CategoryNameItem() { }

	public CategoryNameItem(string category) { }

	public CategoryNameItem(string category, string name, bool removeWhitespaces = true, bool removeSpecialCharacters = true) { }

	public static string CleanString(string value, bool removeWhitespaces = true, bool removeSpecialCharacters = true) { }

	public string get_category() { }

	public string get_name() { }

	public ValueTuple<Boolean, String> SetCategory(string newCategory, bool removeWhitespaces = true, bool removeSpecialCharacters = true) { }

	public ValueTuple<Boolean, String> SetName(string newName, bool removeWhitespaces = true, bool removeSpecialCharacters = true) { }

}

