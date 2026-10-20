namespace UnityEngine.Rendering.HighDefinition;

public class AOVRequestDataCollection : IEnumerable<AOVRequestData>, IEnumerable, IDisposable
{
	private List<AOVRequestData> m_AOVRequestData; //Field offset: 0x10

	public AOVRequestDataCollection(List<AOVRequestData> aovRequestData) { }

	public override void Dispose() { }

	public override IEnumerator<AOVRequestData> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

