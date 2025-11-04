namespace Uncapped;

public class AnimationTimeLine
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<TimeMarker> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortData>b__2_0(TimeMarker a, TimeMarker b) { }

	}

	public TimeMarker[] Marker; //Field offset: 0x10
	[SerializeReference]
	public IUnitEventData TriggerEvent; //Field offset: 0x18

	public AnimationTimeLine() { }

	private bool DataIsSorted() { }

	private bool RunValidation(ref string errorMessage) { }

	private void SortData() { }

}

