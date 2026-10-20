namespace Flexalon;

public interface Layout
{

	public void Arrange(FlexalonNode node, Vector3 layoutSize) { }

	public Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

}

