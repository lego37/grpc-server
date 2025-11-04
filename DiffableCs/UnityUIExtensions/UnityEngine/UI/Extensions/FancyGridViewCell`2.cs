namespace UnityEngine.UI.Extensions;

public abstract class FancyGridViewCell : FancyScrollRectCell<TItemData, TContext>
{

	protected FancyGridViewCell`2() { }

	protected virtual void UpdatePosition(float normalizedPosition, float localPosition) { }

}

