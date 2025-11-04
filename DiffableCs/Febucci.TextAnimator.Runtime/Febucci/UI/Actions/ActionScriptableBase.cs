namespace Febucci.UI.Actions;

public abstract class ActionScriptableBase : ScriptableObject, ITagProvider
{
	[SerializeField]
	private string tagID; //Field offset: 0x18

	public override string TagID
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected ActionScriptableBase() { }

	public abstract IEnumerator DoAction(ActionMarker action, TypewriterCore typewriter, TypingInfo typingInfo) { }

	public override string get_TagID() { }

	public override void set_TagID(string value) { }

}

