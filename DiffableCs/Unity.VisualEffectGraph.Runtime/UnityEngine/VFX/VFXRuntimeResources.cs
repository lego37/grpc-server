namespace UnityEngine.VFX;

internal class VFXRuntimeResources : ScriptableObject
{
	[SerializeField]
	private ComputeShader m_SDFRayMapCS; //Field offset: 0x18
	[SerializeField]
	private ComputeShader m_SDFNormalsCS; //Field offset: 0x20
	[SerializeField]
	private Shader m_SDFRayMapShader; //Field offset: 0x28

	public static VFXRuntimeResources runtimeResources
	{
		 get { } //Length: 218
	}

	internal ComputeShader sdfNormalsCS
	{
		internal get { } //Length: 5
		internal set { } //Length: 82
	}

	internal ComputeShader sdfRayMapCS
	{
		internal get { } //Length: 5
		internal set { } //Length: 82
	}

	internal Shader sdfRayMapShader
	{
		internal get { } //Length: 5
		internal set { } //Length: 82
	}

	public VFXRuntimeResources() { }

	public static VFXRuntimeResources get_runtimeResources() { }

	internal ComputeShader get_sdfNormalsCS() { }

	internal ComputeShader get_sdfRayMapCS() { }

	internal Shader get_sdfRayMapShader() { }

	internal void set_sdfNormalsCS(ComputeShader value) { }

	internal void set_sdfRayMapCS(ComputeShader value) { }

	internal void set_sdfRayMapShader(Shader value) { }

}

