namespace Febucci.UI;

[AddComponentMenu("Febucci/TextAnimator/Typewriter - By Word")]
[HelpURL("https://www.febucci.com/text-animator-unity/docs/typewriters/")]
public class TypewriterByWord : TypewriterCore
{
	[CharsDisplayTime]
	[SerializeField]
	public float waitForNormalWord; //Field offset: 0xA0
	[CharsDisplayTime]
	[FormerlySerializedAs("waitForWordWithPuntuaction")]
	[SerializeField]
	public float waitForWordWithPunctuation; //Field offset: 0xA4
	[CharsDisplayTime]
	[SerializeField]
	public float disappearanceDelay; //Field offset: 0xA8

	public TypewriterByWord() { }

	protected virtual float GetWaitAppearanceTimeOf(int charIndex) { }

	protected virtual float GetWaitDisappearanceTimeOf(int charIndex) { }

	private bool IsCharInsideAnyWord(int charIndex) { }

}

