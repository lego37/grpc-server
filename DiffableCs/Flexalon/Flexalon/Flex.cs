namespace Flexalon;

public static class Flex
{

	public static FlexItem CreateFlexItem(FlexalonNode node, int axis, float childSize, float usedSize, float layoutSize) { }

	public static void Grow(List<FlexItem> items, float space, float gap) { }

	public static void GrowOrShrink(List<FlexItem> items, float usedSpace, float totalSpace, float gap) { }

	public static void Shrink(List<FlexItem> items, float space, float gap) { }

}

