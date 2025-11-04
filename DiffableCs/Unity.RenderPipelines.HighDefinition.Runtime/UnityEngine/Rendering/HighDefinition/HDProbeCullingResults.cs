namespace UnityEngine.Rendering.HighDefinition;

internal class HDProbeCullingResults
{
	private static readonly IReadOnlyList<HDProbe> s_EmptyList; //Field offset: 0x0
	private List<HDProbe> m_VisibleProbes; //Field offset: 0x10

	public IReadOnlyList<HDProbe> visibleProbes
	{
		 get { } //Length: 5
	}

	private static HDProbeCullingResults() { }

	public HDProbeCullingResults() { }

	internal void AddProbe(HDProbe visibleProbes) { }

	public IReadOnlyList<HDProbe> get_visibleProbes() { }

	internal void Reset() { }

}

