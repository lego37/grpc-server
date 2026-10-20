namespace Flexalon;

public interface TransformUpdater
{

	public void PreUpdate(FlexalonNode node) { }

	public bool UpdatePosition(FlexalonNode node, Vector3 position) { }

	public bool UpdateRectSize(FlexalonNode node, Vector2 rect) { }

	public bool UpdateRotation(FlexalonNode node, Quaternion rotation) { }

	public bool UpdateScale(FlexalonNode node, Vector3 scale) { }

}

