namespace Flexalon;

[DisallowMultipleComponent]
[RequireComponent(typeof(FlexalonObject))]
public abstract class LayoutBase : FlexalonComponent, Layout
{

	protected LayoutBase() { }

	public override void Arrange(FlexalonNode node, Vector3 layoutSize) { }

	private void DetectChanges() { }

	protected virtual void DoOnDisable() { }

	protected virtual void DoOnEnable() { }

	protected virtual void Initialize() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	protected virtual void ResetProperties() { }

	protected void SetChildrenFillShrinkSize(FlexalonNode node, Vector3 childSize, Vector3 layoutSize) { }

}

