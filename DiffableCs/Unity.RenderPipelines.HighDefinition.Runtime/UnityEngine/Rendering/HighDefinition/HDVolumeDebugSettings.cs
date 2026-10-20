namespace UnityEngine.Rendering.HighDefinition;

public class HDVolumeDebugSettings : VolumeDebugSettings<HDAdditionalCameraData>
{

	public virtual LayerMask selectedCameraLayerMask
	{
		 get { } //Length: 283
	}

	public virtual Vector3 selectedCameraPosition
	{
		 get { } //Length: 1109
	}

	public virtual VolumeStack selectedCameraVolumeStack
	{
		 get { } //Length: 344
	}

	public virtual Type targetRenderPipeline
	{
		 get { } //Length: 175
	}

	public HDVolumeDebugSettings() { }

	public virtual LayerMask get_selectedCameraLayerMask() { }

	public virtual Vector3 get_selectedCameraPosition() { }

	public virtual VolumeStack get_selectedCameraVolumeStack() { }

	public virtual Type get_targetRenderPipeline() { }

}

