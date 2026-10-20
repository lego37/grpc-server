namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Mesh/MeshRenderer.h")]
public class MeshRenderer : Renderer
{

	public Mesh additionalVertexStreams
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public Mesh enlightenVertexStream
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public int subMeshStartIndex
	{
		[NativeName("GetSubMeshStartIndex")]
		 get { } //Length: 78
	}

	public MeshRenderer() { }

	[RequiredByNativeCode]
	private void DontStripMeshRenderer() { }

	public Mesh get_additionalVertexStreams() { }

	public Mesh get_enlightenVertexStream() { }

	[NativeName("GetSubMeshStartIndex")]
	public int get_subMeshStartIndex() { }

	public void set_additionalVertexStreams(Mesh value) { }

	public void set_enlightenVertexStream(Mesh value) { }

}

