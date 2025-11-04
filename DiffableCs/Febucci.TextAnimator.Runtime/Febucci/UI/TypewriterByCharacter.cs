namespace Febucci.UI;

[AddComponentMenu("Febucci/TextAnimator/Typewriter - By Character")]
[HelpURL("https://www.febucci.com/text-animator-unity/docs/typewriters/")]
public class TypewriterByCharacter : TypewriterCore
{
	[CharsDisplayTime]
	[SerializeField]
	[Tooltip("Wait time for normal letters")]
	public float waitForNormalChars; //Field offset: 0xA0
	[CharsDisplayTime]
	[SerializeField]
	[Tooltip("Wait time for ! ? .")]
	public float waitLong; //Field offset: 0xA4
	[CharsDisplayTime]
	[SerializeField]
	[Tooltip("Wait time for ; : ) - ,")]
	public float waitMiddle; //Field offset: 0xA8
	[SerializeField]
	[Tooltip("-True: only the last punctuaction on a sequence waits for its category time.\n-False: each punctuaction will wait, regardless if it's in a sequence or not")]
	public bool avoidMultiplePunctuactionWait; //Field offset: 0xAC
	[SerializeField]
	[Tooltip("True if you want the typewriter to wait for new line characters")]
	public bool waitForNewLines; //Field offset: 0xAD
	[SerializeField]
	[Tooltip("True if you want the typewriter to wait for all characters, false if you want to skip waiting for the last one")]
	public bool waitForLastCharacter; //Field offset: 0xAE
	[SerializeField]
	[Tooltip("True if you want to use the same typewriter's wait times for the disappearance progression, false if you want to use a different wait time")]
	public bool useTypewriterWaitForDisappearances; //Field offset: 0xAF
	[CharsDisplayTime]
	[SerializeField]
	[Tooltip("Wait time for characters in the disappearance progression")]
	private float disappearanceWaitTime; //Field offset: 0xB0
	[MinValue(0.1)]
	[SerializeField]
	[Tooltip("How much faster/slower is the disappearance progression compared to the typewriter's typing speed")]
	public float disappearanceSpeedMultiplier; //Field offset: 0xB4

	public TypewriterByCharacter() { }

	[CompilerGenerated]
	internal static bool <GetWaitAppearanceTimeOf>g__IsUnicodeNewLine|9_0(ulong unicode) { }

	protected virtual float GetWaitAppearanceTimeOf(int charIndex) { }

	protected virtual float GetWaitDisappearanceTimeOf(int charIndex) { }

}

