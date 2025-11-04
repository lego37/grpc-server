namespace UnityEngine.Rendering.HighDefinition;

internal class HDProbeSystemInternal : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<HDProbe> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <RemoveDestroyedProbes>b__25_0(HDProbe p) { }

	}

	private HashSet<HDProbe> m_BakedProbes; //Field offset: 0x10
	private HashSet<HDProbe> m_RealtimeViewDependentProbes; //Field offset: 0x18
	private HashSet<HDProbe> m_RealtimeViewIndependentProbes; //Field offset: 0x20
	private int m_PlanarProbeCount; //Field offset: 0x28
	private bool m_RebuildPlanarProbeArray; //Field offset: 0x2C
	private HashSet<HDProbe> m_PlanarProbes; //Field offset: 0x30
	private PlanarReflectionProbe[] m_PlanarProbesArray; //Field offset: 0x38
	private BoundingSphere[] m_PlanarProbeBounds; //Field offset: 0x40
	private CullingGroup m_PlanarProbeCullingGroup; //Field offset: 0x48
	public ReflectionSystemParameters Parameters; //Field offset: 0x50
	private Int32[] m_QueryCullResults_Indices; //Field offset: 0x60

	public int bakedProbeCount
	{
		 get { } //Length: 65
	}

	public IEnumerable<HDProbe> bakedProbes
	{
		 get { } //Length: 30
	}

	public IEnumerable<HDProbe> realtimeViewDependentProbes
	{
		 get { } //Length: 30
	}

	public IEnumerable<HDProbe> realtimeViewIndependentProbes
	{
		 get { } //Length: 30
	}

	public HDProbeSystemInternal() { }

	private static Hash128 ComputeStateHashDebug(BoundingSphere[] probeBounds, HDProbe[] probes, int probeCount) { }

	public override void Dispose() { }

	public int get_bakedProbeCount() { }

	public IEnumerable<HDProbe> get_bakedProbes() { }

	public IEnumerable<HDProbe> get_realtimeViewDependentProbes() { }

	public IEnumerable<HDProbe> get_realtimeViewIndependentProbes() { }

	internal HDProbeCullState PrepareCull(Camera camera) { }

	internal void QueryCullResults(HDProbeCullState state, ref HDProbeCullingResults results) { }

	private void RebuildPlanarProbeArrayIfRequired() { }

	internal void RegisterProbe(HDProbe probe) { }

	private static void RemoveDestroyedProbes(HashSet<HDProbe> probes) { }

	internal void UnregisterProbe(HDProbe probe) { }

	private static void UpdateBoundsAndRemoveDestroyedProbes(PlanarReflectionProbe[] probes, BoundingSphere[] bounds, ref int count) { }

}

