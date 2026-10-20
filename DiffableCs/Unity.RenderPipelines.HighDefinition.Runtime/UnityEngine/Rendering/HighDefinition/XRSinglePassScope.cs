namespace UnityEngine.Rendering.HighDefinition;

internal struct XRSinglePassScope : IDisposable
{
	private readonly RenderGraph m_RenderGraph; //Field offset: 0x0
	private readonly HDCamera m_HDCamera; //Field offset: 0x8
	private bool m_Disposed; //Field offset: 0x10

	public XRSinglePassScope(RenderGraph renderGraph, HDCamera hdCamera) { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

}

