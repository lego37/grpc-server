namespace Uncapped.Extensions;

public class HitTestData
{
	[CompilerGenerated]
	private readonly Vector3[] <Corners>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3[] <NormalizedEdges>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Plane[] <Planes>k__BackingField; //Field offset: 0x20

	public Vector3[] Corners
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3[] NormalizedEdges
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Plane[] Planes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HitTestData() { }

	public static HitTestData From2DRect(Camera camera, Rect screenSpaceRect) { }

	[CompilerGenerated]
	public Vector3[] get_Corners() { }

	[CompilerGenerated]
	public Vector3[] get_NormalizedEdges() { }

	[CompilerGenerated]
	public Plane[] get_Planes() { }

	public void PopulateFrom2DRect(Camera camera, Rect screenSpaceRect) { }

}

