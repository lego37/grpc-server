namespace UnityEngine.Rendering.HighDefinition;

internal class LocalVolumetricFogManager
{
	private static LocalVolumetricFogManager m_Manager; //Field offset: 0x0
	private List<LocalVolumetricFog> m_Volumes; //Field offset: 0x10

	public static LocalVolumetricFogManager manager
	{
		 get { } //Length: 383
	}

	private LocalVolumetricFogManager() { }

	public bool ContainsVolume(LocalVolumetricFog volume) { }

	public void DeRegisterVolume(LocalVolumetricFog volume) { }

	public static LocalVolumetricFogManager get_manager() { }

	public List<LocalVolumetricFog> PrepareLocalVolumetricFogData(CommandBuffer cmd, HDCamera currentCam) { }

	public void RegisterVolume(LocalVolumetricFog volume) { }

}

