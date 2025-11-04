namespace Febucci.UI.Core.Parsing;

public class AnimationRegion : RegionBase
{
	private readonly VisibilityMode visibilityMode; //Field offset: 0x20
	public readonly AnimationScriptableBase animation; //Field offset: 0x28

	public AnimationRegion(string tagId, VisibilityMode visibilityMode, AnimationScriptableBase animation) { }

	public void CloseAllOpenedRanges(int endIndex) { }

	public bool IsVisibilityPolicySatisfied(bool visible) { }

	public void OpenNewRange(int startIndex) { }

	public void OpenNewRange(int startIndex, String[] tagWords) { }

	public override void SetupContextFor(TAnimCore animator, ModifierInfo[] modifiers) { }

	public virtual string ToString() { }

	public void TryClosingRange(int endIndex) { }

}

