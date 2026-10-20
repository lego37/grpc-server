namespace Febucci.UI;

[CreateAssetMenu(fileName = "Text Animator Settings", menuName = "Text Animator/Settings", order = 100)]
public sealed class TextAnimatorSettings : ScriptableObject
{
	internal struct Category
	{
		public T defaultDatabase; //Field offset: 0x0
		public bool enabled; //Field offset: 0x0
		public char openingSymbol; //Field offset: 0x0
		public char closingSymbol; //Field offset: 0x0

		public Category`1(char openingSymbol, char closingSymbol) { }

	}

	public const string expectedName = "TextAnimatorSettings"; //Field offset: 0x0
	private static TextAnimatorSettings instance; //Field offset: 0x0
	public Category<AnimationsDatabase> behaviors; //Field offset: 0x18
	public Category<AnimationsDatabase> appearances; //Field offset: 0x28
	public Category<ActionDatabase> actions; //Field offset: 0x38
	public StyleSheetScriptable defaultStyleSheet; //Field offset: 0x48

	public static TextAnimatorSettings Instance
	{
		 get { } //Length: 600
	}

	public TextAnimatorSettings() { }

	public static TextAnimatorSettings get_Instance() { }

	public static void LoadSettings() { }

	public static void SetAllEffectsActive(bool enabled) { }

	public static void SetAppearancesActive(bool enabled) { }

	public static void SetBehaviorsActive(bool enabled) { }

	public static void UnloadSettings() { }

}

