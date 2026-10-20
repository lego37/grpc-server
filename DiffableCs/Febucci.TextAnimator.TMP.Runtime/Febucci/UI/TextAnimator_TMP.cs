namespace Febucci.UI;

[AddComponentMenu("Febucci/TextAnimator/Text Animator - Text Mesh Pro")]
[RequireComponent(typeof(TMP_Text))]
public sealed class TextAnimator_TMP : TAnimCore
{
	private TMP_Text tmpComponent; //Field offset: 0x150
	private TMP_TextInfo textInfo; //Field offset: 0x158
	private TMP_InputField attachedInputField; //Field offset: 0x160
	private bool autoSize; //Field offset: 0x168
	private Rect sourceRect; //Field offset: 0x16C
	private Color sourceColor; //Field offset: 0x17C
	private int tmpFirstVisibleCharacter; //Field offset: 0x18C
	private int tmpMaxVisibleCharacters; //Field offset: 0x190
	private bool componentsCached; //Field offset: 0x194
	private bool isUI; //Field offset: 0x195

	public TMP_Text TMProComponent
	{
		 get { } //Length: 222
	}

	[Obsolete("Please use TMProComponent instead.")]
	public TMP_Text tmproText
	{
		 get { } //Length: 7
	}

	public TextAnimator_TMP() { }

	private void CacheComponentsOnce() { }

	protected virtual void CopyMeshFromSource(ref CharacterData[] characters) { }

	public TMP_Text get_TMProComponent() { }

	public TMP_Text get_tmproText() { }

	protected virtual int GetCharactersCount() { }

	protected virtual TagParserBase[] GetExtraParsers() { }

	public virtual string GetOriginalTextFromSource() { }

	public virtual string GetStrippedTextFromSource() { }

	protected virtual bool HasChangedRenderingSettings() { }

	protected virtual bool HasChangedText(string strippedText) { }

	protected virtual bool IsReady() { }

	protected virtual void OnEnable() { }

	protected virtual void OnForceMeshUpdate() { }

	protected virtual void OnInitialized() { }

	protected virtual void PasteMeshToSource(CharacterData[] characters) { }

	public virtual void SetTextToSource(string text) { }

	[Obsolete("This method is Obsolete. Please check through the 'Characters' array instead.")]
	public bool TryGetNextCharacter(out TMP_CharacterInfo result) { }

}

