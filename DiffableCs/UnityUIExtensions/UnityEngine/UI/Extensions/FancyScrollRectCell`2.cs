namespace UnityEngine.UI.Extensions;

public abstract class FancyScrollRectCell : FancyCell<TItemData, TContext>
{

	protected FancyScrollRectCell`2() { }

	protected override void UpdatePosition(float normalizedPosition, float localPosition) { }

	public virtual void UpdatePosition(float position) { }

}

