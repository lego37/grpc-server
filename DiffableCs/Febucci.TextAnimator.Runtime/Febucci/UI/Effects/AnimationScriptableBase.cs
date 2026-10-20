namespace Febucci.UI.Effects;

public abstract class AnimationScriptableBase : ScriptableObject, ITagProvider
{
	[SerializeField]
	private string tagID; //Field offset: 0x18
	private bool initialized; //Field offset: 0x20

	public override string TagID
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected AnimationScriptableBase() { }

	public abstract void ApplyEffectTo(ref CharacterData character, TAnimCore animator) { }

	public abstract bool CanApplyEffectTo(CharacterData character, TAnimCore animator) { }

	public override string get_TagID() { }

	public abstract float GetMaxDuration() { }

	public void InitializeOnce() { }

	private void OnEnable() { }

	protected override void OnInitialize() { }

	public abstract void ResetContext(TAnimCore animator) { }

	public override void set_TagID(string value) { }

	public override void SetModifier(ModifierInfo modifier) { }

}

