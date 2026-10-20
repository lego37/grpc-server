namespace Febucci.UI.Styles;

[CreateAssetMenu(fileName = "TextAnimator StyleSheet", menuName = "Text Animator/StyleSheet", order = 100)]
public class StyleSheetScriptable : ScriptableObject
{
	[SerializeField]
	private Style[] styles; //Field offset: 0x18
	private bool built; //Field offset: 0x20
	private Dictionary<String, Style> dictionary; //Field offset: 0x28

	public Style[] Styles
	{
		 get { } //Length: 5
		 set { } //Length: 92
	}

	public StyleSheetScriptable() { }

	public void BuildOnce() { }

	public void ForceBuildRefresh() { }

	public Style[] get_Styles() { }

	public void set_Styles(Style[] value) { }

	public bool TryGetStyle(string tag, out Style result) { }

}

