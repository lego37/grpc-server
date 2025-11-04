namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[HideInMenu]
[TrackBindingType(typeof(GameObject))]
public class MarkerTrack : TrackAsset
{

	public virtual IEnumerable<PlayableBinding> outputs
	{
		 get { } //Length: 719
	}

	public MarkerTrack() { }

	public virtual IEnumerable<PlayableBinding> get_outputs() { }

}

