namespace Drawing;

public static class GizmoContext
{
	private static HashSet<Transform> selectedTransforms; //Field offset: 0x0
	internal static bool drawingGizmos; //Field offset: 0x8
	[CompilerGenerated]
	private static int <selectionSize>k__BackingField; //Field offset: 0xC

	public private static int selectionSize
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 88
	}

	private static GizmoContext() { }

	[CompilerGenerated]
	public static int get_selectionSize() { }

	public static bool InActiveSelection(Component c) { }

	public static bool InActiveSelection(Transform tr) { }

	public static bool InSelection(Component c) { }

	public static bool InSelection(Transform tr) { }

	internal static void Refresh() { }

	[CompilerGenerated]
	private static void set_selectionSize(int value) { }

}

