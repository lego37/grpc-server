namespace UnityEngine.Rendering.HighDefinition;

internal abstract class HDRenderPipelineResources : RenderPipelineResources
{

	protected virtual string packagePath
	{
		 get { } //Length: 103
	}

	protected HDRenderPipelineResources() { }

	protected virtual string get_packagePath() { }

}

