namespace UnityEngine.Rendering.HighDefinition;

internal struct HDProbeCullState
{
	private CullingGroup m_CullingGroup; //Field offset: 0x0
	private HDProbe[] m_HDProbes; //Field offset: 0x8
	private Hash128 m_StateHash; //Field offset: 0x10

	internal CullingGroup cullingGroup
	{
		internal get { } //Length: 4
	}

	internal HDProbe[] hdProbes
	{
		internal get { } //Length: 5
	}

	internal Hash128 stateHash
	{
		internal get { } //Length: 11
	}

	internal HDProbeCullState(CullingGroup cullingGroup, HDProbe[] hdProbes, Hash128 stateHash) { }

	internal CullingGroup get_cullingGroup() { }

	internal HDProbe[] get_hdProbes() { }

	internal Hash128 get_stateHash() { }

}

