//Type is in global namespace

internal class VisualEffectActivationClip : PlayableAsset, ITimelineClipAsset
{
	public VisualEffectActivationBehaviour activationBehavior; //Field offset: 0x18

	public override ClipCaps clipCaps
	{
		 get { } //Length: 3
	}

	public VisualEffectActivationClip() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	public override ClipCaps get_clipCaps() { }

}

